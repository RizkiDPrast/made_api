using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Data;

namespace made_api.Controllers
{
    public class _ControllerBase : ControllerBase
    {
        async Task updateProductQty(int productId, ApplicationDbContext db)
        {
            //mariadb  ifnull
            //sql isnull
            await db.Database.ExecuteSqlRawAsync($"update Product set Qty = (select ifnull(sum(StockInOut),0) from StockJournal where ProductId = {productId}) where Id = {productId}");
        }

        // // make sure stockout is in baseunit
        // async Task validateStockQty(int productId, decimal stockOut, ApplicationDbContext db)
        // {
        //     var qty = await db.Product.Where(x => x.Id == productId).Select(x => x.Qty).FirstAsync();
        //     if (qty < stockOut)
        //     {
        //         throwOutOfStock();
        //     }
        // }

        protected async Task updateStock(Sale sales, ApplicationDbContext db)
        {
            var mapUnitCosts = new Dictionary<int, decimal>();
            var p1 = new HashSet<int>();
            foreach (var item in sales.SaleLines)
            {
                if (item.ProductId.HasValue)
                {
                    p1.Add(item.ProductId.Value);
                }
            }
            if (p1.Count > 0)
            {
                mapUnitCosts = db.Product.Where(x => p1.Contains(x.Id)).Select(x => x).ToDictionary(x => x.Id, x => x.PurchasingPrice);
            }

            //var sb = new StringBuilder();y
            var pIds = new Dictionary<int, decimal>();
            foreach (var item in sales.SaleLines.Where(x => x.ProductId.HasValue))
            {
                if (!item.ProductId.HasValue)
                {
                    continue;
                }

                if (!isTrackInventoryActive(item.ProductId.Value, db))
                {
                    continue;
                }

                var stockOut = (decimal)item.Qty;
                var unitId = item.UnitId;
                var unitCost = mapUnitCosts.ContainsKey(item.ProductId.Value) ? mapUnitCosts[item.ProductId.Value] : 0m;
                var unitName = db.Unit.Where(x => x.Id == item.UnitId).Select(x => x.Name).FirstOrDefault();
                var note = String.Format("{0}: {1} {2}", sales.ReceiptCode, item.Qty, unitName);
                //converting to baseunit if required
                var factor = db.ProductUnit.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId).Select(x => new { x.BaseUnitId, x.ToBaseMultiplier }).FirstOrDefault();
                if (factor != null)
                {
                    stockOut *= factor.ToBaseMultiplier;
                    //unitId = factor.BaseUnitId;
                    unitCost *= factor.ToBaseMultiplier;
                }

                item.UnitCost = unitCost;

                // finding remaining stock (from each purchase or initial stock)
                // TODO: test againts invalid stockinout (< 0)
                var journals = await db.StockJournal.Where(x => x.StockInOut > 0 && x.ProductId == item.ProductId).Select(x => new { x.Id, x.StockIn, x.StockOut, x.StockInOut, x.SaleLineIds })
                .OrderBy(x => x.Id)
                .ToListAsync();
                var sql = new List<String>();
                var fullfilled = (decimal)0;
                foreach (var j in journals)
                {
                    if (fullfilled == 0)
                    {
                        // on first loop
                        if (stockOut <= j.StockInOut)
                        {
                            fullfilled = stockOut;
                            sql.Add($@"
                                Update StockJournal 
                                set StockOut = StockOut + {stockOut},
                                SaleLineIds = '{j.SaleLineIds + "," + item.Id}',
                                Note = '{note}'
                                where Id = {j.Id};
                            ");
                            break;
                        }
                        else
                        {
                            fullfilled = j.StockInOut;
                            sql.Add($@"
                                Update StockJournal 
                                set StockOut = StockIn,
                                SaleLineIds = '{j.SaleLineIds + "," + item.Id}',
                                 Note = '{note}'
                                where Id = {j.Id};
                            ");
                        }
                    }
                    else
                    {
                        var remaining = stockOut - fullfilled;
                        if (remaining <= j.StockInOut)
                        {
                            fullfilled += remaining;
                            sql.Add($@"
                                Update StockJournal 
                                set StockOut = StockOut + {remaining},
                                SaleLineIds = '{j.SaleLineIds + "," + item.Id}',
                                 Note = '{note}'
                                where Id = {j.Id};
                            ");
                            break;
                        }
                        else
                        {
                            fullfilled += j.StockInOut;
                            sql.Add($@"
                                Update StockJournal 
                                set StockOut = StockIn,
                                SaleLineIds = '{j.SaleLineIds + "," + item.Id}',
                                 Note = '{note}'
                                where Id = {j.Id};
                            ");
                        }
                    }
                }

                //make sure stockOut has filled
                if (fullfilled < stockOut)
                {
                    throwOutOfStock();
                }

                await db.Database.ExecuteSqlRawAsync(String.Join("", sql));

                if (pIds.ContainsKey(item.ProductId.Value))
                {
                    pIds[item.ProductId.Value] += stockOut;
                }
                else
                {
                    pIds.Add(item.ProductId.Value, stockOut);
                }
            }

            await db.SaveChangesAsync();
            foreach (var pid in pIds)
            {
                // await validateStockQty(pid.Key, pid.Value, db);
                await updateProductQty(pid.Key, db);
            }
        }

        protected async Task updateStock(List<ItemUsage> items, ApplicationDbContext db)
        {
            //var sb = new StringBuilder();
            var pIds = new Dictionary<int, decimal>();
            foreach (var item in items)
            {
                if (!item.ProductId.HasValue)
                {
                    continue;
                }

                if (!isTrackInventoryActive(item.ProductId.Value, db))
                {
                    continue;
                }

                var stockOut = (decimal)item.Qty;
                var unitId = item.UnitId;
                var unitName = db.Unit.Where(x => x.Id == item.UnitId).Select(x => x.Name).FirstOrDefault();

                //converting to baseunit if required
                var factor = db.ProductUnit.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId).Select(x => new { x.BaseUnitId, x.ToBaseMultiplier }).FirstOrDefault();
                if (factor != null)
                {
                    stockOut *= factor.ToBaseMultiplier;
                    unitId = factor.BaseUnitId;
                }

                // finding remaining stock (from each purchase or initial stock)
                // TODO: test againts invalid stockinout (< 0)
                var journals = await db.StockJournal.Where(x => x.StockInOut > 0 && x.ProductId == item.ProductId).Select(x => new { x.Id, x.StockIn, x.StockOut, x.StockInOut, x.ItemUsageIds })
                .OrderBy(x => x.Id)
                .ToListAsync();
                var sql = new List<String>();
                var fullfilled = (decimal)0;
                foreach (var j in journals)
                {
                    if (fullfilled == 0)
                    {
                        // on first loop
                        if (stockOut <= j.StockInOut)
                        {
                            fullfilled = stockOut;
                            sql.Add($@"
                                Update StockJournal 
                                set StockOut = StockOut +{stockOut},
                                ItemUsageIds = '{j.ItemUsageIds + "," + item.Id}',
                                Note = '{"ItemUsage @" + DateTime.Now.ToString()}'
                                where Id = {j.Id};
                            ");
                            break;
                        }
                        else
                        {
                            fullfilled = j.StockInOut;
                            sql.Add($@"
                                Update StockJournal 
                                set StockOut = StockIn,
                                ItemUsageIds = '{j.ItemUsageIds + "," + item.Id}',
                                Note = '{"ItemUsage @" + DateTime.Now.ToString()}'
                                where Id = {j.Id};
                            ");
                        }
                    }
                    else
                    {
                        var remaining = stockOut - fullfilled;
                        if (remaining <= j.StockInOut)
                        {
                            fullfilled += remaining;
                            sql.Add($@"
                                Update StockJournal 
                                set StockOut = StockOut + {remaining},
                                ItemUsageIds = '{j.ItemUsageIds + "," + item.Id}',
                                Note = '{"ItemUsage @" + DateTime.Now.ToString()}'
                                where Id = {j.Id};
                            ");
                            break;
                        }
                        else
                        {
                            fullfilled += j.StockInOut;
                            sql.Add($@"
                                Update StockJournal 
                                set StockOut = StockIn,
                                ItemUsageIds = '{j.ItemUsageIds + "," + item.Id}',
                                Note = '{"ItemUsage @" + DateTime.Now.ToString()}'
                                where Id = {j.Id};
                            ");
                        }
                    }
                }

                //make sure stockOut has filled
                if (fullfilled < stockOut)
                {
                    throwOutOfStock();
                }
                await db.Database.ExecuteSqlRawAsync(String.Join("", sql));

                if (pIds.ContainsKey(item.ProductId.Value))
                {
                    pIds[item.ProductId.Value] += stockOut;
                }
                else
                {
                    pIds.Add(item.ProductId.Value, stockOut);
                }
            }
            await db.SaveChangesAsync();
            foreach (var pid in pIds)
            {
                // await validateStockQty(pid.Key, pid.Value, db);
                await updateProductQty(pid.Key, db);
            }
        }

        protected async Task updateStock(Purchase purchase, ApplicationDbContext db)
        {
            //var sb = new StringBuilder();
            var pIds = new HashSet<int>();
            foreach (var item in purchase.PurchaseLines)
            {
                if (item.ProductId == null)
                {
                    continue;
                }

                if (!isTrackInventoryActive(item.ProductId.Value, db))
                {
                    continue;
                }

                var stockIn = (decimal)item.Qty;
                var unitCost = item.UnitCost;
                var unitId = item.UnitId;
                var unitName = db.Unit.Where(x => x.Id == item.UnitId).Select(x => x.Name).FirstOrDefault();
                var note = String.Format("{0}- {1} {2} Purchased @{3}", purchase.InvoiceNumber, item.Qty, unitName, DateTime.Now.ToString());
                //converting to baseunit if required
                var factor = db.ProductUnit.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId).Select(x => new { x.BaseUnitId, x.ToBaseMultiplier }).FirstOrDefault();
                if (factor != null)
                {
                    stockIn *= factor.ToBaseMultiplier;
                    unitCost *= factor.ToBaseMultiplier;
                    unitId = factor.BaseUnitId;
                }

                var sj = new StockJournal()
                {
                    PurchaseRef = purchase.InvoiceNumber,
                    PurchaseLineId = item.Id,
                    ProductId = item.ProductId.Value,
                    StockIn = stockIn,
                    UnitId = unitId,
                    UnitCost = unitCost,
                    ExpDate = item.ExpDate,

                    StockOut = 0,
                    Note = "Purchase @" + DateTime.Now.ToString(),
                };
                db.StockJournal.Add(sj);

                pIds.Add(item.ProductId.Value);
            }
            await db.SaveChangesAsync();
            foreach (var pid in pIds)
            {
                await updateProductQty(pid, db);
            }
        }

        protected async Task updateStock(StockJournal model, ApplicationDbContext db)
        {
            //FE will update StockInOut. BE only need to update StockOut and keep StockIn untouched
            var ori = await db.StockJournal.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (ori == null)
            {
                throw new Exception("Not Found");
            }

            if (ori.StockInOut != model.StockInOut)
            {
                ori.StockOut = ori.StockIn - model.StockInOut;
                ori.ExpDate = model.ExpDate;
                ori.Note = model.Note;

                await db.SaveChangesAsync();
                await updateProductQty(ori.ProductId, db);
            }
        }


        //protected bool MonthLocked(ApplicationDbContext db)
        //{
        //    // var dn = DateTime.Now.Date.AddMonths(1).AddDays(-DateTime.Now.Day);
        //    // var r = db.MonthlyClosing.Where(x => x.CreatedAt <= dn).Count();
        //    // return r > 0;

        //    var dn = DateTime.Now;
        //    var r = db.MonthlyClosing.Where(x => x.CreatedAt >= dn).Count();
        //    return r > 0;
        //}

        //public static bool MonthLocked(ApplicationDbContext db, DateTime date)
        //{
        //    // var dn = date;
        //    // var r = db.MonthlyClosing.Where(x => x.CreatedAt.Year == dn.Year && x.CreatedAt.Month == dn.Month).Count();
        //    // return r > 0;
        //    // var dn = date.Date.AddMonths(1).AddDays(-date.Day);
        //    var dn = date.ToLocalTime();
        //    var r = db.MonthlyClosing.Where(x => x.CreatedAt >= dn).Count();
        //    return r > 0;
        //}

        //public static DateTime? GetLockAt(ApplicationDbContext db)
        //{
        //    return db.MonthlyClosing.OrderByDescending(x => x.CreatedAt).Select(x => (DateTime?)x.CreatedAt).FirstOrDefault();
        //}

        private bool isTrackInventoryActive(int productId, ApplicationDbContext db)
        {
            return db.Product.Where(x => x.Id == productId).Select(x => x.TrackInventory).FirstOrDefault();
        }

        private void throwOutOfStock()
        {
            throw new Exception("Some product is out of stock. Please find replacement");
        }
    }
}