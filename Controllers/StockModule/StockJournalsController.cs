using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using made_api.Data;
using made_api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using made_api.Classes;

namespace made_api.Controllers.InventoryModule
{
    [Authorize(Roles = C.RoleAdminFinance)]
    [Route("api/[controller]")]
    [ApiController]
    public class StockJournalsController : _ControllerBase
    {
        private readonly ApplicationDbContext db;
        ILogger<StockJournalsController> _logger;
        public StockJournalsController(ApplicationDbContext context, ILogger<StockJournalsController> logger)
        {
            db = context;
            _logger = logger;
        }

        // GET: api/StockJournals
        [HttpGet]
        public IActionResult GetStockJournal([FromQuery] Pagination obj, bool? petShopOnly, bool? expireSoon, string group = null)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }


            obj.Normalize();
            var key = obj.Filter;
            //             var cmd = @"select p.Id ProductId, min(p.unitId) UnitId , c.name categoryName,
            // p.petshopProduct PetShopProduct,

            // concat(ifnull(p.sku,''), ' - ', p.name) ProductName,
            // min(u.Name) UnitName, sum(ifnull(sj.StockIn, 0) - ifnull(sj.StockOut,0)) Qty,
            // expdate,
            // max(date_add(sj.CreatedAt, interval 7 hour)) ModifiedAt, 
            // (select sj2.note from StockJournal sj2 where sj2.productId = p.id order by sj2.createdAt desc limit 1) LastNote,
            // min(p.minimumQty) MinimumQty,
            // p.purchasingPrice, p.sellingprice
            // from product p 
            // left join stockjournal sj on sj.ProductId = p.id
            // join unit u on p.unitId = u.id
            // join category c on p.categoryId = c.id
            // where p.discontinued = 0 and p.trackinventory = 1 
            // and (1=@p0 or 
            // (
            // p.Name like @p1
            // or p.Sku like @p1
            // or sj.Note like @p1
            // or u.name like @p1
            // or c.name like @p1
            // ))
            // group by p.Id, p.sku, p.name, expdate
            // order by c.name, p.sku, p.name
            // ";
            // var sql = db.StockOpnameViewModel.FromSqlRaw(cmd, String.IsNullOrWhiteSpace(key) ? 1 : 0, "%" + key + "%");

            var sql = db.StockJournal.Include(x => x.Product)
            .Where(x => !x.HideZeroStock);
            if (key != null)
            {
                sql = sql.Where(x =>
                x.PurchaseRef.Contains(key)
                || x.Product.Name.Contains(key)
                || (x.Product.CategoryId == null || x.Product.Category.Name.Contains(key))
                || x.Note.Contains(key)
                || x.Product.Sku.Contains(key)
                || x.Unit.Name.Contains(key)
                );
            }

            if (petShopOnly.HasValue)
            {
                sql = sql.Where(x => x.Product.PetShopProduct == petShopOnly.Value);
            }

            if (!String.IsNullOrWhiteSpace(group))
            {
                sql = sql.Where(x => x.Product.ProductGroup == group);
            }

            if (expireSoon.HasValue && expireSoon.Value){
                //var n = DateTime.Now.Date.AddDays(7);
                var now = DateTime.Now.Date;
                var n = new DateTime(now.Year, now.Month + 1, 1);
                sql = sql.Where(x => x.Product.Qty > 0 && x.ExpDate != null 
                && x.ExpDate.Value.Date <= n);
            }

            sql
            .OrderBy(x => x.Product.CategoryId.HasValue).ThenBy(x => x.Product.Category.Name)
            .OrderBy(x => x.Product.Sku)
            .OrderBy(x => x.Product.Name);
            ;

            var count = sql.Count();
            if (!obj.ShowAllRows)
            {
                sql = sql.Skip(obj.Skip).Take(obj.Take);
            }

            obj.RowsNumber = count;
            obj.Rows = sql.Cast<object>().ToList();

            return Ok(obj);
        }

        // POST: api/StockJournals
        [HttpPost]
        public async Task<IActionResult> PostStockJournal([FromBody] StockJournal model)
        {
            if (model == null)
            {
                return BadRequest("Invalid parameters");
            }

            using (var con = db.Database.BeginTransaction())
            {
                try
                {
                    //updating stock (not using trigger)
                    await updateStock(model, db);

                    con.Commit();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.GetBaseException().Message, ex);
                    throw;
                }
            }


            return CreatedAtAction("GetStockJournal", new { }, model);
        }



        private bool StockJournalExists(int id)
        {
            return db.StockJournal.Any(e => e.Id == id);
        }
    }
}