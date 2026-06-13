using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using made_api.Data;

namespace made_api.Services
{
    public class ImportResult
    {
        public int InsertedCount { get; set; }
        public int UpdatedCount { get; set; }
        public int SkippedCount { get; set; }
        public HashSet<String> Failed { get; set; }

        public ImportResult()
        {
            Failed = new HashSet<String>();
        }
    }
    public class ExcelManager
    {
        ApplicationDbContext db;
        public ExcelManager(ApplicationDbContext db)
        {
            this.db = db;
        }
        public async Task<ImportResult> ImportCustomersAsync(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(path);
            }

            if (path.LastIndexOf(".xlsx") != path.Length - 5)
            {
                throw new FileFormatException("xlsx customer file format is required");
            }
            var mapAnimalTypes = await db.AnimalType.ToDictionaryAsync(x => x.Name.ToLower(), x => x.Id);
            var wb = new XLWorkbook(path);
            return await processWb(wb, mapAnimalTypes);
        }

        public async Task<ImportResult> ImportCustomersAsync(Stream stream)
        {
            var mapAnimalTypes = await db.AnimalType.ToDictionaryAsync(x => x.Name.ToLower(), x => x.Id);
            var wb = new XLWorkbook(stream);
            return await processWb(wb, mapAnimalTypes);
        }

        private async Task<ImportResult> processWb(XLWorkbook wb, Dictionary<string, int> mapAnimalTypes)
        {
            if (mapAnimalTypes == null) { 
                mapAnimalTypes = new Dictionary<string, int>();
            }

            KeyValuePair<string, int>? defaultAnimalType = mapAnimalTypes.Count > 0 ? mapAnimalTypes.First() : null;

            var result = new ImportResult();
            using (var trx = db.Database.BeginTransaction())
            {
                try
                {
                    foreach (var ws in wb.Worksheets)
                    {
                        if (!validateCustomerWs(ws))
                        {
                            result.Failed.Add($"Sheet {ws.Name}:Invalid format source");
                            continue;
                        }

                        var clients = new HashSet<Client>();
                        
                        var tr = ws.Row(4);
                        while (!tr.Cell(2).IsEmpty())
                        {
                            var code = tr.Cell(2).Value.ToString().Trim();
                            var name = tr.Cell(3).Value.ToString().Trim();
                            var phones = tr.Cell(4).Value.ToString()?.Trim().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? new string[0];
                            var address = tr.Cell(5).Value.ToString().Trim();
                            var pets = tr.Cell(6).Value.ToString()?.Trim().Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? new string[0];

                            if (String.IsNullOrWhiteSpace(code)
                                || String.IsNullOrWhiteSpace(name) 
                                )
                            {
                                result.SkippedCount++;
                                tr = tr.RowBelow();
                                continue;
                            }

                            var c = db.Client.Include(x => x.Patients).FirstOrDefault(x => x.Code == code);
                            var updating = true;
                            //var skip = false;
                            if (c == null)
                            {
                                updating = false;
                                c = new Client()
                                {
                                    Code = code,
                                    Name = name,
                                    WaPhone = phones.Count() > 0 ? phones[0] : null,
                                    OtherPhones = phones.Count()> 1 ? String.Join(",", phones.Where(x => x != phones[0])) : null
                                };
                                result.InsertedCount++;
                            }
                            else { 
                                c.Name = name;
                                if (phones.Count() > 0)
                                {
                                    c.WaPhone = phones[0];
                                    if (phones.Count() > 1)
                                    {
                                        c.OtherPhones = String.Join(",", phones.Where(x => x != phones[0]));
                                    }
                                }
                            }
                           
                            if (pets.Length > 0)
                            {
                                var cPets = new List<Patient>();
                                var i = 0;
                                foreach (var p in pets)
                                {
                                    var petArr = p.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
                                    if (petArr.Count == 1)
                                    {
                                        // set default animalType if any
                                        if (defaultAnimalType == null)
                                        {
                                            continue;
                                        }
                                        petArr.Add(defaultAnimalType.Value.ToString());
                                        petArr.Reverse();
                                    }
                                    else if (petArr.Count == 2) {
                                        var petTypeName = petArr[0].ToLower();
                                        if (!mapAnimalTypes.ContainsKey(petTypeName))
                                        {
                                            continue;
                                        }
                                        var petTypeId = mapAnimalTypes[petTypeName];
                                        petArr[0] = petTypeId.ToString();
                                    } else {
                                        continue;
                                    }
                                    var pname = petArr[1];
                                    var pTypeId = 0;
                                    if (!int.TryParse(petArr[0], out pTypeId))
                                    {
                                        continue;
                                    }

                                    if (updating)
                                    {
                                        if (c.Patients.FirstOrDefault(x => x.Name == p) == null)
                                        {
                                            c.Patients.Add(
                                                new Patient()
                                                {
                                                    AnimalTypeId = pTypeId,
                                                    Name = pname
                                                }
                                            );
                                            result.UpdatedCount++;
                                        }
                                        else
                                        {
                                            // skip = true;
                                            result.SkippedCount++;
                                        }
                                    }
                                    else
                                    {
                                        if (cPets.FirstOrDefault(x => x.Name == p) != null)
                                        {
                                            continue;
                                        }
                                        cPets.Add(
                                            new Patient()
                                            {
                                                AnimalTypeId = pTypeId,
                                                Name = pname
                                            }
                                        );
                                    }
                                    i++;
                                }

                                if (!updating)
                                {
                                    c.Patients = cPets;
                                }
                            }
                            if (!updating)
                            {
                                clients.Add(c);
                            }
                            tr = tr.RowBelow();
                        }

                        await db.Client.AddRangeAsync(clients);
                        try
                        {
                            await db.SaveChangesAsync();
                        }
                        catch (System.Exception e)
                        {
                            result.Failed.Add($"Sheet {ws.Name}: {e.GetBaseException().Message}");
                        }
                    }

                    await trx.CommitAsync();

                }
                catch (System.Exception)
                {
                    await trx.RollbackAsync();
                    throw;
                }
            }
            return result;
        }

        public async Task<ImportResult> ImportProductsAsync(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException(path);
            }

            if (path.LastIndexOf(".xlsx") != path.Length - 5)
            {
                throw new FileFormatException("xlsx products file format is required");
            }

            var wb = new XLWorkbook(path);
            return await processWbProduct(wb);
        }

        public async Task<ImportResult> ImportProductsAsync(Stream stream)
        {
            var wb = new XLWorkbook(stream);
            return await processWbProduct(wb);
        }
        public async Task<ImportResult> processWbProduct(XLWorkbook wb)
        {
            var defaultUnit = db.Unit.FirstOrDefault();
            if (defaultUnit == null)
            {
                defaultUnit = new Unit()
                {
                    Name = "Unit",
                    Description = "Unit or EA (Each) as default unit"
                };
                db.Unit.Add(defaultUnit);
                await db.SaveChangesAsync();
            }

            var result = new ImportResult();

            using (var trx = db.Database.BeginTransaction())
            {
                try
                {
                    IXLWorksheet ws = null;
                    if (!wb.TryGetWorksheet("PRODUCT_DATA", out ws))
                    {
                        result.Failed.Add("Worksheet PRODUCT_DATA was not found. Please use correct Product file template for import.");
                        return result;
                    }

                    if (!validateProductWs(ws))
                    {
                        result.Failed.Add($"Sheet {ws.Name}:Invalid format source");
                        return result;
                    }

                    var categories = await db.Category.AsNoTracking().ToListAsync();
                    var random = new Random();
                    var products = new HashSet<Product>();
                    var newCategories = new HashSet<string>();
                    var tr = ws.Row(2);
                    var i = 0;
                    while (!tr.Cell(2).IsEmpty())
                    {

                        i++;
                        if (i > 100000)
                        {
                            result.Failed.Add("Maximum of 100.000 rows has been reached. Please copy remaining rows to new excel file then repeat import process.");
                            return result;
                        }

                        var name = tr.Cell(2).GetString();
                        if (String.IsNullOrWhiteSpace(name))
                        {
                            result.SkippedCount++;
                            tr = tr.RowBelow();
                            continue;
                        }

                        var sku = tr.Cell(1).GetString().Trim();
                        if (String.IsNullOrWhiteSpace(sku)) {
                            var nm = name.Trim();
                            sku = (name.Length > 4 ? name.Substring(0, 4) : name).ToUpper() + $"-{random.Next(1000000, 1000000000)}.{random.Next(10, 1000)}";
                        }
                            var category = tr.Cell(3).GetString().Trim();
                        var cost = 0d;
                        try
                        {
                            cost = tr.Cell(4).GetDouble();
                        }
                        catch (System.Exception)
                        {
                        }
                        var price = 0d;
                        try
                        {
                            price = tr.Cell(5).GetDouble();
                        }
                        catch (System.Exception)
                        {
                        }

                        string? group = null;
                        if (int.TryParse(tr.Cell(6).GetString(), out int groupIx)) {
                            var validGroupCount = ProductGroup.ValidGroups.Count;
                            if (groupIx > -1 && groupIx < validGroupCount) { 
                                group = ProductGroup.ValidGroups[groupIx];
                            }
                        }
                        

                        if (name == null)
                        {
                            result.Failed.Add($"Row: {tr.RowNumber()}, Name could not be null");
                            tr = tr.RowBelow();
                            continue;
                        }

                        var cat = categories.FirstOrDefault(x => x.Name == category);
                        if (cat == null && !newCategories.Contains(category))
                        {
                            newCategories.Add(category);
                        }                        

                        var ori = db.Product.Where(x => x.Name == name || x.Sku == sku).FirstOrDefault();
                        if (ori != null)
                        {
                            var hasNewCat = false;
                            if (category != null)
                            {
                                if (cat == null)
                                {                                    
                                    ori.Category = cat;
                                    hasNewCat = true;
                                }
                            }

                            if (ori.Name != name
                            || ori.PurchasingPrice != (decimal)cost
                            || ori.NetPrice != (decimal)price
                            || ori.ProductGroup != group
                            || hasNewCat
                            )
                            {

                                ori.Name = name;
                                ori.PurchasingPrice = (decimal)cost;
                                ori.NetPrice = (decimal)price;
                                ori.ProductGroup = group;
                                ori.SellingPrice = ori.NetPrice
                                    + ori.Markup + ori.MarkupPercent / 100 * ori.NetPrice + ori.ProductionCost
                                    - ori.Discount - ori.DiscountPercent / 100 * ori.NetPrice;
                                result.UpdatedCount++;
                            }
                            else
                            {
                                result.SkippedCount++;
                            }

                            tr = tr.RowBelow();
                            continue;
                        }


                        var product = new Product()
                        {
                            Sku = sku,
                            Name = name,
                            Category = new Category() { Name = category },
                            CategoryId = cat?.Id,
                            PurchasingPrice = (decimal)cost,
                            NetPrice = (decimal)price,
                            ProductGroup = group,
                            UnitId = defaultUnit.Id
                        };

                        product.SellingPrice = product.NetPrice
                                    + product.Markup + product.MarkupPercent / 100 * product.NetPrice + product.ProductionCost
                                    - product.Discount - product.DiscountPercent / 100 * product.NetPrice;


                        products.Add(product);
                        result.InsertedCount++;
                        tr = tr.RowBelow();
                    }

                    var newCats = newCategories.Select(x => new Category() { Name = x }).ToList();
                    await db.Category.AddRangeAsync(newCats);
                    await db.SaveChangesAsync();
                    foreach (var item in products.Where(x => x.Category != null))
                    {
                        var cat = newCats.FirstOrDefault(x => x.Name == item.Category.Name);
                        if (cat != null)
                        {
                            item.Category = null;
                            item.CategoryId = cat.Id;
                        }
                    }

                    await db.Product.AddRangeAsync(products);
                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch (System.Exception e)
                    {
                        result.Failed.Add($"Sheet {ws.Name}: Row: {tr.RowNumber()} {e.GetBaseException().Message}");
                    }

                    await trx.CommitAsync();

                }
                catch (System.Exception e)
                {
                    await trx.RollbackAsync();
                    throw e;
                }
            }
            return result;

        }

        private bool validateCustomerWs(IXLWorksheet ws)
        {
            return ws.Cell("B3").Value.ToString().Trim().Equals("Code", StringComparison.CurrentCultureIgnoreCase)
            && ws.Cell("C3").Value.ToString().Trim().Equals("Owner", StringComparison.CurrentCultureIgnoreCase)
            && ws.Cell("D3").Value.ToString().Trim().Equals("Phones", StringComparison.CurrentCultureIgnoreCase)
            && ws.Cell("E3").Value.ToString().Trim().Equals("Address", StringComparison.CurrentCultureIgnoreCase)
            && ws.Cell("F3").Value.ToString().Trim().Equals("Pets", StringComparison.CurrentCultureIgnoreCase)
            ;
        }

        public bool validateProductWs(IXLWorksheet ws)
        {
            return
            ws.Cell("A1").Value.ToString().Trim().Equals("Code (SKU)", StringComparison.CurrentCultureIgnoreCase)
            && ws.Cell("B1").Value.ToString().Trim().Equals("Name", StringComparison.CurrentCultureIgnoreCase)
            && ws.Cell("C1").Value.ToString().Trim().Equals("Category", StringComparison.CurrentCultureIgnoreCase)
            && ws.Cell("D1").Value.ToString().Trim().Equals("Cost", StringComparison.CurrentCultureIgnoreCase)
            && ws.Cell("E1").Value.ToString().Trim().Equals("Price", StringComparison.CurrentCultureIgnoreCase)
            && ws.Cell("F1").Value.ToString().Trim().Equals("Group", StringComparison.CurrentCultureIgnoreCase)
            ;
        }
    }
}