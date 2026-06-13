using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Classes;
using made_api.Data;

namespace Ovxpcc.Controllers.SalesModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesManagersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SalesManagersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/SalesManagers
        [HttpGet]
        public async Task<IEnumerable<SalesManager>> GetSalesManager()
        {
            var model = await _context.SalesManager.OrderByDescending(x => x.Id).ToListAsync();
            foreach (var item in model)
            {
                item.CreatedAt = item.CreatedAt;
            }

            var openModel = new SalesManager()
            {
                Id = 0,
                CreatedAt = DateTime.Now,
            };
            model.Insert(0, openModel);

            return model;
        }

        // GET: api/SalesManagers
        [HttpGet("select-data")]
        public async Task<IEnumerable<SalesManager>> GetSalesManagerForSelect()
        {
            var model = await _context.SalesManager.AsNoTracking()
                .Include(x => x.Sales)
                .Include(x => x.CashInOuts)
                .Include(x => x.DepositTransactions)
                .OrderByDescending(x => x.Id).ToListAsync();
            foreach (var item in model)
            {
                item.CreatedAt = item.CreatedAt;
            }

            return model;
        }

        // GET: api/SalesManagers
        [HttpGet("select-data-simple")]
        public async Task<IEnumerable<object>> GetSalesManagerForSelectSimple()
        {
            var model = await _context.SalesManager.AsNoTracking()                
                .OrderByDescending(x => x.Id)
                .Select(x => new { 
                    id = x.Id,
                    closingDate = x.CreatedAt,
                    countSales = x.Sales.Count,
                    countCashInOuts = x.CashInOuts.Count,
                    countDeposits = x.DepositTransactions.Count,
                })
                .ToListAsync();
            
            return model;
        }

        // GET: api/SalesManagers/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSalesManager([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            SalesManager salesManager = null;
            if (id == 0)
            {
                var sales = _context.Sale.Where(x => x.SalesManagerId == null).ToList();
                var cashInOuts = _context.CashInOut.Where(x => x.SalesManagerId == null).ToList();
                var deposits = _context.DepositTransaction.Where(x => x.SalesManagerId == null).ToList();
                salesManager = new SalesManager()
                {
                    Id = 0,
                    Sales = sales,
                    CashInOuts = cashInOuts,
                    DepositTransactions = deposits
                };
            }
            else
            {
                salesManager = await _context.SalesManager.Include(x => x.Sales).Include(x => x.CashInOuts).Include(x => x.DepositTransactions).FirstOrDefaultAsync(x => x.Id == id);
            }

            if (salesManager == null)
            {
                return NotFound();
            }
            salesManager.CreatedAt = salesManager.CreatedAt;
            return Ok(salesManager);
        }



        // POST: api/SalesManagers
        // daily closing
        // post to General Ledger
        [HttpPost]
        public async Task<IActionResult> PostSalesManager(PettyCashModel pmodel)
        {
            if (pmodel == null) return BadRequest("Invalid params");

            var pettycash = pmodel.PettyCash;
            if (pettycash < 0) return BadRequest("Pettycash could not less than 0");

            var cashInHand = _context.CashInOut.Sum(x => (decimal?)x.CashIn - x.CashOut) ?? 0;
            if (pettycash > cashInHand)
            {
                return BadRequest($"Insufficient remaining Cash in hand. Available cash in hand = {cashInHand.ToString("n2")}");
            }

            using (var ctx = _context.Database.BeginTransaction())
            {
                try
                {

                    var model = new SalesManager();

                    var sales = await _context.Sale.Include(x => x.SaleLines).ThenInclude(x => x.Product).Include(x => x.DepositTransactions).Where(x => !x.IsClosed).ToListAsync();
                    var deposits = await _context.DepositTransaction.Where(x => x.SalesManagerId == null).ToListAsync();
                    foreach (var item in sales)
                    {
                        item.IsClosed = true;
                    }

                    model.Sales = sales;
                    model.DepositTransactions = deposits;

                    var cio = await _context.CashInOut.Where(x => x.SalesManagerId == null).ToListAsync();
                    // no row means no petty cash transaction
                    // cashInHand == pettycash means no petty cash changes is required
                    if (cio.Count > 0 || pettycash < cashInHand)
                    {
                        // followins is no longer needed as cash from sales is separated
                        model.CashInOuts = cio ?? new List<CashInOut>();
                        //model.CashInOuts.Add(cashInOut);

                        if (pettycash < cashInHand)
                        {
                            var cashOut = cashInHand - pettycash;
                            var cashInOut = new CashInOut()
                            {
                                CashOut = cashOut,
                                TransferToSales = true,
                                Note = "CashInHand closing adjustment"
                            };
                            model.CashInOuts.Add(cashInOut);

                            // the remaining petty cash == pettycash
                        }
                    }

                    _context.SalesManager.Add(model);
                    await _context.SaveChangesAsync();

                   
                    //// start posting to GL
                    //var glPoster = new GlPoster(_context);
                    //var descriptionPrefix = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 5) + ": ";
                    //await glPoster.PostDailySalesAsync(sales, descriptionPrefix);
                    //await glPoster.PostDailyDepositAsync(deposits, descriptionPrefix);
                    //await glPoster.PostDailyPettyCashAsync(model.CashInOuts.ToList(), descriptionPrefix);

                    ctx.Commit();

                    return CreatedAtAction("GetSalesManager", new { id = model.Id }, new SalesManager() { 
                     CreatedAt = model.CreatedAt   
                    });

                }
                catch (System.Exception)
                {
                    ctx.Rollback();
                    throw;
                }
            }
        }

        private bool SalesManagerExists(int id)
        {
            return _context.SalesManager.Any(e => e.Id == id);
        }
    }

    public class PettyCashModel
    {
        public decimal PettyCash { get; set; }
    }

}