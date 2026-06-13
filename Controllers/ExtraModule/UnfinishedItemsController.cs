using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using made_api.Data;
using made_api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using made_api.Classes;

namespace made_api.Controllers.SalesModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnfinishedItemsController : _ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SalesController> _logger;
        public UnfinishedItemsController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<SalesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Sales
        [HttpGet("Untransferred")]
        public IActionResult GetUntransferred([FromQuery] Pagination obj)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }

            obj.Normalize();

            var sql = _context.ItemUsage.Include(x => x.Client)
                .AsNoTracking();

                sql = sql.Where(x => !x.TransferedToReceipt);

            if (obj.Filter != null)
            {
                var key = obj.Filter;
                sql = sql.Where(x =>
                            x.Category.Contains(key)
                                || x.ItemName.Contains(key)
                                || x.Client.Code.Contains(key)
                                || x.Client.Name.Contains(key)

                            );
            }

            var count = sql.Count();
            if (obj.SortBy != null && !obj.SortByValidate(new String[] { "Id", "ItemName", "ModifiedAt", "CreatedAt", "TransferedToReceipt", "Category", "Client.Code" }))
            {
                return BadRequest("Invalid sorting value");
            }

            sql = sql.OrderBy($"{obj.SortBy ?? "CreatedAt"} {obj.Sort}");

            if (!obj.ShowAllRows)
            {
                sql = sql.Skip(obj.Skip).Take(obj.Take);
            }

            obj.Rows = sql.Cast<object>().ToList();

            return Ok(obj);
        }

        [HttpGet("UnpaidSaleLine")]
        public IActionResult GetUnPaidSaleLine([FromQuery] Pagination obj)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }

            obj.Normalize();

            var sql = _context.SaleLine.Include(x => x.Sale)
                .AsNoTracking();

                sql = sql.Where(x => x.Sale.Unpaid > 0 && x.Sale.SaleLineId == null);

            if (obj.Filter != null)
            {
                var key = obj.Filter;
                sql = sql.Where(x =>
                            x.Sale.Note.Contains(key)
                            || x.Sale.ReceiptCode.Contains(key)
                                || x.ItemName.Contains(key)                                
                            );
            }

            var count = sql.Count();
            if (obj.SortBy != null && !obj.SortByValidate(new String[] { "Id", "ItemName", "ModifiedAt", "CreatedAt" }))
            {
                return BadRequest("Invalid sorting value");
            }

            sql = sql.OrderBy($"{obj.SortBy ?? "CreatedAt"} {obj.Sort}");

            if (!obj.ShowAllRows)
            {
                sql = sql.Skip(obj.Skip).Take(obj.Take);
            }

            var model = sql.ToList();
            foreach (var item in model)
            {
                item.Sale = new Sale(){
                    ReceiptCode = item.Sale.ReceiptCode,
                    Unpaid = item.Sale.Unpaid,
                    Note = item.Sale.Note                    
                };
            }
            obj.Rows = model.Cast<object>().ToList();

            return Ok(obj);
        }

    }
}