 using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Data;
using made_api.Models;
using System.Linq.Dynamic.Core;

namespace made_api.Controllers.DepositModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepositTransactionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DepositTransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/DepositTransactions
        [HttpGet]
        public async Task<IActionResult> GetAsync([FromQuery] Pagination pager, DateTime? date)
        {
            if (pager == null)
            {
                return BadRequest("Invalid call");
            }

            pager.Normalize();

            var key = !String.IsNullOrWhiteSpace(pager.Filter) ? pager.Filter.ToLower() : String.Empty;

            var sql = _context.DepositTransaction
                .AsNoTracking()
                .Include(x => x.Client).Where(x =>
                 key == "" || x.Note.Contains(key)
                 || x.DepositCode.Contains(key)
                 || (x.Client != null && (x.Client.Code.Contains(key) || x.Client.Name.Contains(key) || x.Client.Address.Contains(key)
                 || x.Client.Email.Contains(key) || x.Client.WaPhone.Contains(key) || x.Client.OtherPhones.Contains(key)))
            );

            if (date.HasValue)
            {
                var d = date.Value.ToLocalTime().Date;
                sql = sql.Where(x => x.CreatedAt.Date == d);
            }

            if (!pager.SortByValidate(new[] { "Id", "CreatedAt", "ModifiedAt", "DepositCode" }))
            {
                return BadRequest();
            }

            sql = sql.OrderBy($"{pager.SortBy ?? "ModifiedAt"} {pager.Sort}");

            pager.RowsNumber = await sql.CountAsync();

            if (!pager.ShowAllRows)
            {
                sql = sql.Skip(pager.Skip).Take(pager.Take);
            }

            var model = sql.ToList();
            foreach (var item in model)
            {
                item.ClientName = item.Client.Code + " - " + item.Client.Name;
            }

            pager.RowsNumber = _context.DepositTransaction.Count();
            pager.Rows = model.Cast<object>().ToList();

            return Ok(pager);
        }

        [HttpGet("Today")]
        public IActionResult GetDepositTransactionToday()
        {
            var model = _context.DepositTransaction.Include(x => x.Client).Where(x => x.SalesManagerId == null).Select(x =>
              new
              {
                  x.Id,
                  x.SalesManagerId,
                  x.ClientId,
                  x.SaleId,
                  x.DepositCode,
                  x.Debit,
                  x.Credit,
                  x.Note,
                  x.IsForBoarding,
                  x.PaymentType,
                  createdAt = x.CreatedAt,
                  clientName = $"{x.Client.Code} - {x.Client.Name}"
              }
            ).ToList();

            return Ok(model);
        }

        [HttpGet("ByClient")]
        public async Task<IActionResult> GetDepositByClient([FromQuery] int clientId)
        {
            var model = await _context.DepositTransaction.Where(x => x.ClientId == clientId).SumAsync(
                x => x.Credit - x.Debit);

            return Ok(model);
        }

        [HttpGet("TotalDeposit")]
        public async Task<IActionResult> GetTotalDeposit()
        {
            var model = await _context.DepositTransaction.SumAsync(
                x => x.Credit - x.Debit);

            return Ok(model);
        }

        [HttpGet("BalanceAllClients")]
        public async Task<IActionResult> GetClientBalances()
        {
            // SOOO SLOW: use sql instead
            //var model = await (from dt in _context.DepositTransaction
            //                   group dt by dt.ClientId into d
            //                   where d.Sum(x => x.Credit - x.Debit) != 0
            //                   select new
            //                   {
            //                       Id = d.Key,
            //                       Name = d.Min(x => x.Client.Name),
            //                       CustomerData = d.Min(x => x.Client.Code + " " + x.Client.Name),
            //                       Balance = d.Sum(x => x.Credit - x.Debit),
            //                       LastNote = d.Where(x => x.Id == d.Max(y => y.Id)).Select(x => x.Note).FirstOrDefault()
            //                   }).ToListAsync();

            // ALOT BETTER !!!
            //MSSQL
            //             var sql = @"select c.Id, c.[Name], concat(c.Code, ' ', c.[Name]) CustomerData, isnull(sum(d.credit - d.debit),0) Balance,
            // (select top 1 Note from DepositTransaction where ClientId = c.Id order by Id desc) LastNote
            // from DepositTransaction d join client c on c.Id = d.ClientId
            // group by c.Id, c.[Name], c.Code
            // having isnull(sum(d.credit - d.debit), 0) <> 0
            // order by c.[Code], c.[Name]";
            //MariaDB
            var sql = @" select c.Id, c.Name, concat(c.Code, ' ', c.Name) CustomerData, ifnull(sum(d.credit - d.debit),0) Balance,
      (select Note from DepositTransaction where ClientId = c.Id order by Id desc limit 1) LastNote
      from DepositTransaction d join client c on c.Id = d.ClientId
      group by c.Id, c.Name, c.Code
      having ifnull(sum(d.credit - d.debit), 0) <> 0
      order by c.Code, c.Name";
            var model = await _context.ClientDeposit.FromSqlRaw(sql).ToListAsync();

            return Ok(model);
        }

        [HttpGet("{id}"), AllowAnonymous]
        public IActionResult Get([FromRoute] int id)
        {
            var d = _context.DepositTransaction.Include(x => x.Client).Where(x => x.Id == id).FirstOrDefault();
            if (d.Client != null)
            {
                d.ClientName = d.Client.Code + " - " + d.Client.Name;
            }
            return Ok(d);
        }


        // POST: api/DepositTransactions
        [HttpPost]
        public async Task<IActionResult> PostDepositTransaction([FromBody] DepositTransaction depositTransaction)
        {
            if (depositTransaction.Debit > 0)
            {
                var saldo = _context.DepositTransaction.Where(x => x.ClientId == depositTransaction.ClientId).Sum(x => x.Credit - x.Debit);
                if (depositTransaction.Debit > saldo)
                {
                    return BadRequest("Client does'n have enough deposit. Deposit Payback (D) was failed");
                }
            }

            _context.DepositTransaction.Add(depositTransaction);
            await _context.SaveChangesAsync();

            await _context.Entry(depositTransaction).ReloadAsync();

            var client = await _context.Client.Select(x => new { x.Id, x.Code, x.Name }).FirstOrDefaultAsync(x => x.Id == depositTransaction.ClientId);

            depositTransaction.ClientName = client.Code + " - " + client.Name;

            return Ok(depositTransaction);
        }

        private bool DepositTransactionExists(int id)
        {
            return _context.DepositTransaction.Any(e => e.Id == id);
        }
    }
}