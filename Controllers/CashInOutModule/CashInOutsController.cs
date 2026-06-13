using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Data;
using made_api.Models;

namespace made_api.Controllers.CashInOutModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class CashInOutsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CashInOutsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/CashInOUts
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] Pagination obj)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }
            obj.Normalize();

            var key = !String.IsNullOrWhiteSpace(obj.Filter) ? obj.Filter.ToLower() : String.Empty;

            var sql = _context.CashInOut
                .AsNoTracking();
            if (key != null)
            {
                sql = sql.Where(x =>
                    x.Note.Contains(key)
                 );
            }
            sql = sql.OrderByDescending(x => x.CreatedAt);

            var count = sql.Count();

            if (!obj.ShowAllRows)
            {
                sql = sql.Skip(obj.Skip).Take(obj.Take);
            }

            obj.RowsNumber = count;
            obj.Rows = await sql.Cast<object>().ToListAsync();

            return Ok(obj);
        }

        [HttpGet("Today")]
        public IActionResult GetToday()
        {
            var model = _context.CashInOut.Where(x => x.SalesManagerId == null);
            foreach (var item in model)
            {
                item.CreatedAt = item.CreatedAt;
            }

            return Ok(model);
        }

        [HttpGet("TotalPettyCash")]
        public IActionResult GetTotalPettyCash()
        {
            var model = _context.CashInOut.Sum(x => (decimal?)x.CashIn - x.CashOut) ?? 0;

            return Ok(model);
        }

        // POST: api/CashInOuts
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CashInOut model)
        {
            if (model == null) return BadRequest("Invalid params");

            if (model.CashOut > 0)
            {
                var cashInHand = model.CashIn + await _context.CashInOut
                .SumAsync(x => (decimal?)x.CashIn - x.CashOut);

                if (cashInHand < model.CashOut)
                {
                    return BadRequest("Insufficient Cash in hand. Please add more cash (Cash in)");
                }
            }

            //using (var ctx = _context.Database.BeginTransaction())
            //{
            //    try
            //    {

            //        _context.CashInOut.Add(model);
            //        await _context.SaveChangesAsync();

            //        if (model.UserId != null)
            //        {
            //            if (model.CashIn > 0 || model.CashOut <= 0)
            //            {
            //                //only for cash advance: not for saving
            //                return BadRequest("Only Cash Advance is supported");
            //            }
            //            else
            //            {
            //                _context.CashAdvance.Add(new CashAdvance()
            //                {
            //                    UserId = model.UserId,
            //                    Value = -model.CashOut,
            //                    CashInOutId = model.Id,                                
            //                });

            //            }
            //        }

            //        await _context.SaveChangesAsync();
            //        ctx.Commit();

            //        return Ok(model);
            //    }
            //    catch (System.Exception ex)
            //    {
            //        ctx.Rollback();
            //        throw ex;
            //    }
            //}

            return Ok(model);
        }
    }
}
