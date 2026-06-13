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
    public class StockOpnamesController : _ControllerBase
    {
        private readonly ApplicationDbContext db;
        ILogger<StockOpnamesController> _logger;
        public StockOpnamesController(ApplicationDbContext context, ILogger<StockOpnamesController> logger)
        {
            db = context;
            _logger = logger;
        }

        // GET: api/StockOpnames
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] Pagination obj)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }


            obj.Normalize();

            var sql = db.StockOpname.OrderByDescending(x => x.CreatedAt).AsQueryable();

            var count = await sql.CountAsync();
            if (!obj.ShowAllRows)
            {
                sql = sql.Skip(obj.Skip).Take(obj.Take);
            }

            var model = await sql.ToListAsync();
            foreach (var item in model)
            {
                item.CreatedAt = item.CreatedAt;
            }

            obj.RowsNumber = count;
            obj.Rows = model.Cast<object>().ToList();

            return Ok(obj);
        }

        // GET: api/StockOpnames
        [HttpGet("datas")]
        public async Task<IActionResult> GetDatas([FromQuery] Pagination obj, int stockOpnameId, bool? petShopOnly, string group = null)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }


            obj.Normalize();

            var sql = db.StockOpnameData.Include(x => x.Product)
            .Where(x => x.StockOpnameId == stockOpnameId);

            var key = obj.Filter;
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

            sql = sql
        .OrderBy(x => x.Product.CategoryId.HasValue).ThenBy(x => x.Product.Category.Name)
            .OrderBy(x => x.Product.Sku)
            .OrderBy(x => x.Product.Name);
            ;

            var count = await sql.CountAsync();
            if (!obj.ShowAllRows)
            {
                sql = sql.Skip(obj.Skip).Take(obj.Take);
            }

            obj.RowsNumber = count;
            obj.Rows = sql.Cast<object>().ToList();

            return Ok(obj);
        }



        // POST: api/StockOpnames
        [HttpPost]
        public async Task<IActionResult> PostStockOpname()
        {

            using (var con = db.Database.BeginTransaction(
                
            ))
            {
                try
                {
                    var so = new StockOpname();
                    db.StockOpname.Add(so);
                    await db.SaveChangesAsync();
                    //cloning stocks
                    var n = await db.Database.ExecuteSqlInterpolatedAsync($@"
                   insert into StockOpnameData
(`StockOpnameId`, 
    `CreatedAt`,
    `CreatedBy`,
    `ModifiedAt`,
    `ModifiedBy`,
    `ProductId`,
    `UnitId`,
    `PurchaseRef`,
    `PurchaseLineId`,
    `StockIn`,
    `StockOut`,
    `ExpDate`,
    `Note`,
    `CreatedByName`,
    `ModifiedByName`,
    `ItemUsageIds`,
    `SaleLineIds`,
    `UnitCost`)
SELECT 
	{so.Id},
    `CreatedAt`,
    `CreatedBy`,
    `ModifiedAt`,
    `ModifiedBy`,
    `ProductId`,
    `UnitId`,
    `PurchaseRef`,
    `PurchaseLineId`,
    `StockIn`,
    `StockOut`,
    `ExpDate`,
    `Note`,
    `CreatedByName`,
    `ModifiedByName`,
    `ItemUsageIds`,
    `SaleLineIds`,
    `UnitCost`
FROM `StockJournal`
where `HideZeroStock` = 0;
                   ");
                    //hide zero balanced stock
                    var m = await db.Database.ExecuteSqlRawAsync($@"
                    update StockJournal set HideZeroStock = 1 where StockInOut = 0;
                   ");


                    con.Commit();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.GetBaseException().Message, ex);
                    throw;
                }
            }


            return Ok();
        }



        private bool StockOpnameExists(int id)
        {
            return db.StockOpname.Any(e => e.Id == id);
        }
    }
}