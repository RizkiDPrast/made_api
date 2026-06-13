using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using made_api.Classes;
using made_api.Data;
using made_api.Models;

namespace made_api.Controllers.PurchaseModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchasesController : _ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PurchasesController> _logger;
        public PurchasesController(ApplicationDbContext context, ILogger<PurchasesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Purchases
        [HttpGet]
        public async Task<IActionResult> GetPurchase([FromQuery] Pagination pager, bool? isPaid, DateTime? purchaseAt)
        {
            if (pager == null)
            {
                return new EmptyResult();
            }
            pager.Normalize();

            var model = _context.Purchase.Include(x => x.PurchaseLines).ThenInclude(x => x.Product).ThenInclude(x => x.Category)
                .Include(x => x.PurchaseLines).ThenInclude(x => x.Unit).AsQueryable();
            if (pager.Filter != null)
            {
                model = model.Where(x =>
                x.InvoiceNumber.Contains(pager.Filter)
                || (x.SupplierName.Contains(pager.Filter)));
            }

            if (isPaid.HasValue) {
                model = model.Where(x => x.IsPaid == isPaid);
            }

            if (purchaseAt.HasValue) {
                var pdate = purchaseAt.Value;
                model = model.Where(x => x.PurchaseDate.Year == pdate.Year && x.PurchaseDate.Month == pdate.Month && x.PurchaseDate.Day == pdate.Day);
            }


            if (!pager.SortByValidate(new[] { "Id", "PurchaseDate", "InvoiceNumber", "TotalCost", "TotalQty", "SupplierName", "ModifiedAt" }))
            {
                return BadRequest();
            }

            model = model.OrderBy($"{pager.SortBy ?? "ModifiedAt"} {pager.Sort}");

            pager.RowsNumber = await model.CountAsync();

            if (!pager.ShowAllRows)
            {
                model = model.Skip(pager.Skip).Take(pager.Take);
            }

            var data = model.Select(x => new Purchase()
            {
                Id = x.Id,
                InvoiceNumber = x.InvoiceNumber,
                Supplier = x.Supplier,
                SupplierName = x.SupplierName,
                SupplierId = x.SupplierId,
                RealCost = x.RealCost,
                TotalCost = x.TotalCost,
                TotalQty = x.TotalQty,
                PurchaseDate = x.PurchaseDate,
                IsPaid = x.IsPaid,
                PaidAt = x.PaidAt,
                AccountCode = x.AccountCode,
                PurchaseLines = x.PurchaseLines.Select(y => new PurchaseLine()
                {
                    Id = y.Id,
                    LineCost = y.LineCost,
                    UnitId = y.UnitId,
                    ProductId = y.ProductId,
                    Qty = y.Qty,
                    Product = y.Product,
                    CategoryName = y.Product.Category != null ? y.Product.Category.Name : "",
                    UnitName = y.Unit.Name,
                }).ToList()
            });

            pager.Rows = await data.Cast<Object>().ToListAsync();

            return Ok(pager);
        }

        // GET: api/Purchases/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPurchase([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = await _context.Purchase.Include(x => x.PurchaseLines)
                .OrderByDescending(x => x.PurchaseDate)
                .Select(x => new
                {
                    x.Id,
                    x.InvoiceNumber,
                    x.Supplier,
                    x.SupplierId,
                    x.SupplierName,
                    x.RealCost,
                    x.TotalCost,
                    x.TotalQty,
                    PurchaseDate = x.PurchaseDate,
                    IsPaid = x.IsPaid,
                    PaidAt = x.PaidAt,
                    AccountCode = x.AccountCode,
                    PurchaseLines = x.PurchaseLines.Select(y => new
                    {
                        y.Id,
                        y.LineCost,
                        y.UnitId,
                        y.ProductId,
                        y.Qty,
                        y.Product,
                        y.ExpDate,
                        y.ItemName,
                        CategoryName = y.Product.Category.Name,
                        UnitName = y.Unit.Name
                    })
                }).FirstOrDefaultAsync(x => x.Id == id);
            return Ok(model);
        }


        public struct StatusModel {
            [System.ComponentModel.DataAnnotations.Required]
            public String AccountCode { get; set; }
        }

        // PUT: api/Purchases/5/status
        // only being used to set the invoice to paid along with related Credit Account used
        [HttpPut("{id}/status")]
        public async Task<IActionResult> PutStatusPurchase([FromRoute] int id, [FromBody] StatusModel statusModel)
        {
            var model = await _context.Purchase.Include(x => x.PurchaseLines).ThenInclude(x => x.Product).FirstOrDefaultAsync(x => x.Id == id);
            if (model == null) {
                return BadRequest($"Purchase Id {id} was not found");
            }

            if (model.IsPaid)
            {
                return BadRequest("This invoice has completed, no modification is allowed");
            }

            if (!statusModel.AccountCode.StartsWith("1100")) {
                return BadRequest("Only Bank or Cash account type is allowed");
            }

            model.IsPaid = true;
            model.AccountCode = statusModel.AccountCode;
            model.PaidAt = DateTime.Now;
            await _context.SaveChangesAsync();

            //// start posting to GL
            //var glPoster = new GlPoster(_context);
            //var descriptionPrefix = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 5) + " - " + model.SupplierName;
            //// we need to Include Product for each PurchaseLine
            //await glPoster.PostPurchases(new List<Purchase> { model}, descriptionPrefix + ": ", false);

            return Ok();
        }

            // PUT: api/Purchases/5
            [HttpPut("{id}")]
        public  IActionResult PutPurchase([FromRoute] int id, [FromBody] Purchase purchase)
        {
            return BadRequest();
            //if (id != purchase.Id)
            //{
            //    return BadRequest();
            //}

            //foreach (var item in purchase.PurchaseLines.Where(x => x.ForDeletion).ToList())
            //{
            //    _context.Entry(item).State = EntityState.Deleted;
            //    purchase.PurchaseLines.Remove(item);
            //}

            //foreach (var item in purchase.PurchaseLines)
            //{
            //    if (item.Id > 0)
            //    {
            //        _context.Entry(item).State = EntityState.Modified;
            //    }
            //    else
            //    {
            //        _context.Entry(item).State = EntityState.Added;
            //    }

            //}

            //purchase.PurchaseDate = purchase.PurchaseDate.ToLocalTime();
            //_context.Entry(purchase).State = EntityState.Modified;

            //try
            //{
            //    await _context.SaveChangesAsync();
            //}
            //catch (DbUpdateConcurrencyException)
            //{
            //    if (!PurchaseExists(id))
            //    {
            //        return NotFound();
            //    }
            //    else
            //    {
            //        throw;
            //    }
            //}

            //return NoContent();
        }

        // POST: api/Purchases
        [HttpPost]
        public async Task<IActionResult> PostPurchase([FromBody] Purchase purchase)
        {
            if (purchase == null || purchase.PurchaseLines == null || purchase.PurchaseLines.Count == 0)
            {
                return BadRequest("Invalid purchase params");
            }

            if (purchase.RealCost <= 0)
            {
                return BadRequest("Real cost can not less than or equal to 0");
            }

            purchase.TotalQty = purchase.PurchaseLines.Sum(x => x.Qty);
            purchase.TotalCost = purchase.PurchaseLines.Sum(x => x.LineCost);


            if (purchase.RealCost > purchase.TotalCost)
            {
                return BadRequest("Real cost can not more than Gross Cost. Please consider add more item.");
            }

            if (purchase.SupplierId != null)
            {
                var sName = _context.Supplier.Where(x => x.Id == purchase.SupplierId).Select(x => x.Name).FirstOrDefault();
                if (String.IsNullOrWhiteSpace(sName))
                {
                    return BadRequest("Invalid supplier id");
                }
                purchase.SupplierName = sName;
            }

            if(purchase.IsPaid)
            {
                if (String.IsNullOrWhiteSpace(purchase.AccountCode)) {
                    return BadRequest("Credit Account Code is required for Paid invoice");
                }

                if (!purchase.AccountCode.StartsWith("1100"))
                {
                    return BadRequest("Only Bank or Cash account type is allowed");
                }

                purchase.IsPaid = true;
                purchase.AccountCode = purchase.AccountCode;
                purchase.PaidAt = DateTime.Now;
            }

            using (var con = _context.Database.BeginTransaction())
            {
                try
                {
                    foreach (var item in purchase.PurchaseLines)
                    {
                        item.Product = null;
                        item.UnitCost = item.LineCost / item.Qty;
                        if (item.ExpDate.HasValue)
                        {
                            item.ExpDate = item.ExpDate.Value.ToLocalTime();
                            //TODO: add warning on near expired
                        }
                    }
                    purchase.PurchaseDate = purchase.PurchaseDate.ToLocalTime();
                    _context.Purchase.Add(purchase);
                    await _context.SaveChangesAsync();

                    //updating stock (not using trigger)
                    await updateStock(purchase, _context);

                    //// start posting to GL
                    //var glPoster = new GlPoster(_context);
                    //var descriptionPrefix = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 5) + " - " + purchase.SupplierName;
                    //// we need to Include Product for each PurchaseLine
                    //await glPoster.PostPurchases(await _context.Purchase.Include(x => x.PurchaseLines).ThenInclude(x => x.Product).Where(x => x.Id == purchase.Id).ToListAsync(), descriptionPrefix + ": ", true);

                    con.Commit();
                }
                catch (Exception ex)
                {
                    con.Rollback();
                    _logger.LogError(ex.GetBaseException().Message, ex);
                    throw ex;
                }
            }

            return CreatedAtAction("GetPurchase", new { id = purchase.Id }, purchase);
        }

        // DELETE: api/Purchases/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePurchase([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var purchase = await _context.Purchase.FindAsync(id);
            if (purchase == null)
            {
                return NotFound();
            }

            _context.Purchase.Remove(purchase);
            await _context.SaveChangesAsync();

            return Ok(purchase);
        }

        private bool PurchaseExists(int id)
        {
            return _context.Purchase.Any(e => e.Id == id);
        }
    }
}