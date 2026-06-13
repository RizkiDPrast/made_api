using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Classes;
using made_api.Data;

namespace made_api.Controllers.Admin
{
    [Route("api/[controller]")]
    [Authorize(Roles = C.RoleAdmin)]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext db)
        {
            _context = db;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new string[] { "EqualizeStock" });
        }

        [HttpGet("EqualizeStock")]
        public async Task<IActionResult> EqualizeStockAsync()
        {
            var sql = @"insert into stockjournal(CreatedAt, ModifiedAt, productId, unitId, unitCost, stockIn, Note)
select now(),now(), p.id, p.unitId, p.PurchasingPrice, p.Qty, '[MANUAL_INIT]' from stockjournal sj
right join product p on sj.ProductId = p.id
where p.TrackInventory = 1 and sj.id is null;";
            var ProductMissedInStockJournal = await _context.Database.ExecuteSqlRawAsync(sql);

            sql = @"update product p set qty = (select ifnull(sum(StockInOut),0) from StockJournal where productId = p.id)
where id in 
(select id from product where TrackInventory = 1);";
            var UpdatedProductQty = await _context.Database.ExecuteSqlRawAsync(sql);

            return Ok(new
            {
                ProductMissedInStockJournal,
                UpdatedProductQty
            });

        }

    }

}