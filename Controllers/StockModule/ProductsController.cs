using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Classes;
using made_api.Data;
using made_api.Models;

namespace made_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {

        private readonly ApplicationDbContext db;

        public ProductsController(ApplicationDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] Pagination pager, bool discontinued, bool? outOfStock, string group = null)
        {
            pager.Normalize();

            var model = db.Product.Include(x => x.ProductUnits).Include(x => x.Category).AsQueryable();

            if (pager.Filter != null)
            {
                var q = pager.Filter;
                model = model.Where(x =>
                x.Name.Contains(q)
                || x.Sku.Contains(q)
                || x.Notes.Contains(q)
                );
            }

            if (group != null && group != "")
            {
                model = model.Where(x => x.ProductGroup == group);
            }

            model = model.Where(x => x.Discontinued == discontinued);

            if (outOfStock.HasValue)
            {
                if (outOfStock.Value)
                {
                    model = model.Where(x => x.TrackInventory && x.Qty <= x.MinimumQty);
                }
                else
                {
                    model = model.Where(x => x.TrackInventory && x.Qty > x.MinimumQty);
                }
            }

            if (!pager.SortByValidate(new[] { "Id", "Name", "Sku", "Notes", "ModifiedAt", "productgroup" }))
            {
                return BadRequest();
            }

            model = model.OrderBy($"{pager.SortBy ?? "ModifiedAt"} {pager.Sort}");

            pager.RowsNumber = await model.CountAsync();
            if (!pager.ShowAllRows)
            {
                model = model.Skip(pager.Skip).Take(pager.Take);
            }

            pager.Rows = await model.Cast<Object>().ToListAsync();

            return Ok(pager);
        }

        [HttpGet("GetProductGroups")]
        public IActionResult GetProductGroups() {

            return Ok(ProductGroup.ValidGroups);
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = await db.Product.Include(x => x.ProductUnits).FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, [FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != product.Id)
            {
                return BadRequest();
            }

            //if product unit is changed, remove all subunits
            var old = await db.Product.Where(x => x.Id == product.Id).Select(x => new { x.UnitId, x.TrackInventory }).FirstOrDefaultAsync();
            if (product.UnitId != old.UnitId)
            {
                db.ProductUnit.RemoveRange(db.ProductUnit.Where(x => x.ProductId == product.Id));
                await db.SaveChangesAsync();
            }

            product.SellingPrice = product.NetPrice
                                    + product.Markup + product.MarkupPercent / 100 * product.NetPrice + product.ProductionCost
                                    - product.Discount - product.DiscountPercent / 100 * product.NetPrice;


            db.Entry(product).State = EntityState.Modified;

            try
            {
                await db.SaveChangesAsync();

                if (!old.TrackInventory && product.TrackInventory)
                {
                    var tot = await db.StockJournal.Where(x => x.ProductId == product.Id).SumAsync(x => (decimal?)x.StockIn - x.StockOut) ?? 0;

                    var sIn = tot > 0 ? 0 : tot;
                    var sOut = tot > 0 ? tot : 0;

                    db.StockJournal.Add(
                        new StockJournal()
                        {
                            ProductId = product.Id,
                            StockIn = sIn + product.Qty,
                            StockOut = sOut,
                            UnitId = product.UnitId,
                            Note = "[InitialStock]"
                        }
                        );

                }
                else if (old.TrackInventory && !product.TrackInventory)
                {

                    var tot = await db.StockJournal.Where(x => x.ProductId == product.Id).SumAsync(x => (decimal?)x.StockIn - x.StockOut) ?? 0;

                    var sIn = tot > 0 ? 0 : tot;
                    var sOut = tot > 0 ? tot : 0;

                    db.StockJournal.Add(
                       new StockJournal()
                       {
                           ProductId = product.Id,
                           StockIn = sIn,
                           StockOut = sOut,
                           UnitId = product.UnitId,
                           Note = String.Format("Tracking Inventory for the product is disabled. [{0}]", User.Identity.Name),
                       }
                       );

                }
                await db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok();
        }

        // POST: api/Products
        [HttpPost]
        public async Task<IActionResult> PostProduct([FromBody] Product product)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            product.SellingPrice = product.NetPrice
                                    + product.Markup + product.MarkupPercent / 100 * product.NetPrice + product.ProductionCost
                                    - product.Discount - product.DiscountPercent / 100 * product.NetPrice;
            db.Product.Add(product);

            if (product.TrackInventory)
            {
                db.StockJournal.Add(
                    new StockJournal()
                    {
                        Product = product,
                        StockIn = product.Qty,
                        UnitId = product.UnitId,
                        Note = "[InitialStock]"
                    }
                    );

            }
            await db.SaveChangesAsync();

            return Ok(product);
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = await db.Product.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            db.Product.Remove(product);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (System.Exception ex)
            {

                return BadRequest(ex.GetBaseException().Message);
            }

            return Ok(product);
        }


        [HttpGet("ValidateSku")]
        [AllowAnonymous]
        public async Task<IActionResult> ValidateSku(string sku, int id)
        {
            var model = await db.Product.FirstOrDefaultAsync(x => (id == 0 ? true : x.Id != id) && x.Sku == sku);
            if (model != null)
            {
                string f = String.Format("SKU: {0} has been used", sku);

                return Ok(f);
            }
            return Ok(true);
        }


        public struct UpdateTrackedModel
        {
            public int Id { get; set; }
            public decimal Qty { get; set; }
            public bool Active { get; set; }
        }

        [HttpPost("updateTrackInvStatus")]
        public async Task<IActionResult> PostUpdateTrackInventoryStatus([FromBody] UpdateTrackedModel model)
        {
            var unitId = await db.Product.Where(x => x.Id == model.Id).Select(x => x.UnitId).FirstOrDefaultAsync();
            if (unitId == 0)
            {
                return BadRequest("Product id was not found");
            }

            var r = await db.Database.ExecuteSqlRawAsync("Update Product set TrackInventory = {0}, Qty = {1} where Id like {2}", model.Active ? 1 : 0, model.Qty, model.Id);

            var tot = await db.StockJournal.Where(x => x.ProductId == model.Id).SumAsync(x => (decimal?)x.StockIn - x.StockOut) ?? 0;

            var sIn = tot > 0 ? 0 : tot;
            var sOut = tot > 0 ? tot : 0;

            if (!model.Active)
            {
                db.StockJournal.Add(
                    new StockJournal()
                    {
                        ProductId = model.Id,
                        StockIn = sIn,
                        StockOut = sOut,
                        UnitId = unitId,
                        Note = String.Format("Tracking Inventory for the product is disabled. [{0}]", User.Identity.Name),
                    }
                    );
            }
            else
            {

                db.StockJournal.Add(
                    new StockJournal()
                    {
                        ProductId = model.Id,
                        StockIn = sIn + model.Qty,
                        StockOut = sOut,
                        UnitId = unitId,
                        Note = "[InitialStock]"
                    }
                    );
            }

            await db.SaveChangesAsync();


            return Ok(new { model.Id });
        }

        private bool ProductExists(int id)
        {
            return db.Product.Any(e => e.Id == id);
        }

    }
}