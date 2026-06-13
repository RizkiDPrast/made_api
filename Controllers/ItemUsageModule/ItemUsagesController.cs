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

namespace made_api.Controllers.ItemUsageModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemUsagesController : _ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ItemUsagesController> _logger;
        public ItemUsagesController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<ItemUsagesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get([FromQuery] Pagination obj, bool? transferred)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }

            obj.Normalize();

            var sql = _context.ItemUsage.Include(x => x.Client)
                .AsNoTracking();

            if (transferred.HasValue)
            {
                sql = sql.Where(x => x.TransferedToReceipt == transferred.Value);
            }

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

        [HttpGet("Client/{id}")]
        public IActionResult GetByClient([FromRoute] int id, [FromQuery] Pagination obj, bool? transferred)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }

            obj.Normalize();

            var sql = _context.ItemUsage.Include(x => x.Client)
            .Where(x => x.ClientId == id)
                .AsNoTracking();

            if (transferred.HasValue)
            {
                sql = sql.Where(x => x.TransferedToReceipt == transferred.Value);
            }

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

        [HttpGet("Patient/{id}")]
        public IActionResult GetByPatient([FromRoute] int id, [FromQuery] Pagination obj, bool? transferred)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }

            obj.Normalize();

            var sql = _context.ItemUsage.Include(x => x.Client)
            .Where(x => x.PatientId == id)
                .AsNoTracking();

            if (transferred.HasValue)
            {
                sql = sql.Where(x => x.TransferedToReceipt == transferred.Value);
            }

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

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ItemUsage model)
        {
            if (model == null)
            {
                return BadRequest("Invalid null ItemUsage");
            }

            using (var ctx = _context.Database.BeginTransaction())
            {
                try
                {
                    var item = model;

                    item.Id = 0;
                    item.Client = null;
                    item.Patient = null;
                    item.Unit = null;
                    item.Product = null;

                    if (item.ProductId < 1)
                    {
                        item.ProductId = null;
                    }
                    var p = item.Qty * item.UnitPrice;
                    item.LineTotal = p - item.MoneyDiscount - (p * (decimal)item.PercentDiscount / 100);
                    await _context.ItemUsage.AddAsync(item);
                    await _context.SaveChangesAsync();

                    //updating stock (not using trigger)
                    await updateStock(new List<ItemUsage> { item }, _context);
                    await _context.SaveChangesAsync();

                    ctx.Commit();
                    return Ok(model);
                }
                catch (Exception ex)
                {
                    ctx.Rollback();
                    _logger.LogError(ex.GetBaseException().Message, ex);
                    return BadRequest(ex.GetBaseException().Message);
                }
            }

        }

    }
}