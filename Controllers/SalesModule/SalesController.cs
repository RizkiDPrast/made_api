using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using made_api.Data;
using made_api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using made_api.Classes;
using Microsoft.AspNetCore.Authorization;

namespace made_api.Controllers.SalesModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : _ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpContext _httpContext;
        private readonly ILogger<SalesController> _logger;
        public SalesController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<SalesController> logger)
        {
            _context = context;
            _httpContext = httpContextAccessor.HttpContext;
            _logger = logger;
        }


        [HttpGet("Unpaid")]
        public async Task<IActionResult> GetUnpaid()
        {
            var model = await _context.Sale.Include(x => x.Client).Where(x => x.Unpaid > 0 && x.SaleLineId == null).ToListAsync();
            return Ok(model);
        }
        // GET: api/Sales
        [HttpGet]
        public IActionResult Get([FromQuery] Pagination obj, int? salesManagerId, DateTime? date1, DateTime? date2, bool? showIncompleteReceipt = false)
        {
            if (obj == null)
            {
                return BadRequest("Invalid call");
            }

            obj.Normalize();

            var key = obj.Filter != null ? obj.Filter.ToLower() : String.Empty;
            if (showIncompleteReceipt == true)
            {
                key = "";
            }
            var sql = _context.Sale.Include(x => x.Client)
                .AsNoTracking()
                .Where(x =>
                (showIncompleteReceipt == false || x.IsTracked) &&  // TODO: remove if has no reference
             (key == "" || x.Note.Contains(key)
                || x.ReceiptCode.Contains(key)
                || (x.Client != null && (x.Client.Code.Contains(key) || x.Client.Name.Contains(key) || x.Client.Address.Contains(key)
                || x.Client.Email.Contains(key) || x.Client.OtherPhones.Contains(key)))
              )
            );

            if (salesManagerId == null)
            {                
            } else if(salesManagerId == 0) {
                sql = sql.Where(x => x.SalesManagerId == null);
            }
            else
            {
                sql = sql.Where(x => x.SalesManagerId == salesManagerId);
            }

            if (date1 != null)
            {
                date1 = date1.Value.ToLocalTime().Date;

                if (date2 == null)
                {
                    sql = sql.Where(x => x.CreatedAt.Date == date1);
                }
                else
                {
                    date2 = date2.Value.ToLocalTime().Date.AddDays(1);
                    sql = sql.Where(x => x.CreatedAt >= date1 && x.CreatedAt < date2);

                }
            }

            sql = sql.OrderByDescending(x => x.CreatedAt);

            //if (obj.SortBy.IsNotNullOrEmpty())
            //{
            //    Expression<Func<Sales, object>> func = null;
            //    switch (obj.SortBy)
            //    {                   
            //        default:
            //            func = (x) => x.ReceiptCode;
            //            break;
            //    }

            //}
            //else
            //{
            //    sql = sql.OrderByDescending(x => x.CreatedAt);
            //}

            var count = sql.Count();
            var model = sql.Skip(obj.Skip).Take(obj.Take).ToList();

            List<string[]> datas = new List<string[]>();

            //object data = new
            //{
            //    draw = draw,
            //    recordsTotal = db.Client.Count(),
            //    recordsFiltered = count,
            //    data = Clients
            //};

            obj.RowsNumber = _context.Sale.Count();
            obj.Rows = model.Cast<object>().ToList();

            return Ok(obj);
        }

        // for pos printer
        [HttpGet("{id}"), AllowAnonymous]
        public IActionResult GetOne([FromRoute] int id)
        {
            var s = _context.Sale.AsNoTracking().Include(x => x.Client).Include(x => x.SaleLines).ThenInclude(x => x.Unit).Where(x => x.Id == id).FirstOrDefault();
            foreach (var item in s.SaleLines)
            {
                item.Sale = null;
                item.DebtSale = null;
                if (item.UnitId > 0)
                {
                    item.UnitName = item.Unit.Name;
                }
            }

            return Ok(s);
        }


        [HttpGet("unpaid/client/{clientId}")]
        public async Task<ActionResult> GetClientUnpaid([FromRoute] int clientId)
        {
            var debts = await _context.Sale.Where(x => x.ClientId == clientId && x.Unpaid > 0 && x.SaleLineId == null)
            .Select(x => new { x.Id, x.ReceiptCode, Total = x.Unpaid }).ToListAsync();

            return Ok(debts);
        }

        [HttpGet("today")]
        public async Task<IEnumerable<Sale>> GetSalesToday()
        {
            var model = await _context.Sale.Include(x => x.Client).Where(x => !x.IsClosed).ToListAsync();
            foreach (var item in model)
            {
                item.SaleDate = item.SaleDate;
            }
            return model;
        }

        //POST: api/Sales
        [HttpPost]
        public async Task<IActionResult> PostSales([FromBody] Sale sales)
        {
            sales.Client = null;

            sales.OnSiteId = OnSite.GetOpenOnSiteIdFromClient(sales.ClientId, _context);

            if (sales.SaleLines == null || sales.SaleLines.Count == 0)
            {
                return BadRequest("Please select at least a product");
            }

            foreach (var item in sales.SaleLines)
            {
                item.Calculate();
                item.CreatedAt = DateTime.Now;
            }


            int? osId = null;
            if (sales.ClientId > 0)
            {
                //insert onsiteid
                osId = _context.OnSite.Where(x => !x.Deleted && x.ClientId == sales.ClientId).Select(x => (int?)x.Id).FirstOrDefault();
                sales.OnSiteId = osId;

                //check client debts
                var debts = await _context.Sale.Where(x => x.ClientId == sales.ClientId && x.Unpaid > 0 && x.SaleLineId == null)
                .Select(x => new { x.Id, x.ReceiptCode, x.Unpaid }).ToListAsync();
                foreach (var debt in debts)
                {
                    // var sls = sales.SaleLines.Where(x => x.DebtSaleId != null).ToList();
                    // if(sls == null || sls.Count() != 1){
                    //     return BadRequest($"Client still has debt with total {debt.Total.ToString("N0")}. Debt repayment should be made.");
                    // }
                    // var sl = sls[0];
                    // if(sl.DebtSaleId != debt.Id){
                    //     return BadRequest("Invalid id for debt repayment. Please refresh the browser");
                    // }
                    // if(sl.LineTotal != debt.Total){
                    //     return BadRequest($"Client still has debt with total {debt.Total.ToString("N0")}. Debt repayment with equal amount should be made.");
                    // }
                    //   foreach (var item in sales.SaleLines)
                    // {
                    //     if(item.DebtSaleId == debt.Id){
                    //         item.ItemName = $"[{debt.ReceiptCode}] Pelunasan";
                    //         item.UnitPrice = debt.Total;
                    //         item.UnitId = 1;
                    //         item.Qty = 1;
                    //         item.MoneyDiscount = 0;
                    //         item.PercentDiscount = 0;
                    //     }
                    // }   

                    var sls = sales.SaleLines.Where(x => x.DebtSaleId == debt.Id).FirstOrDefault();
                    if (sls != null)
                    {
                        if (sls.LineTotal != debt.Unpaid)
                        {
                            return BadRequest($"Client's debt on receipt {debt.ReceiptCode} is {debt.Unpaid.ToString("N0")}. Debt repayment with equal amount should be made.");
                        }
                        sls.ItemName = $"[{debt.ReceiptCode}] Pelunasan";
                        sls.UnitPrice = debt.Unpaid;
                        sls.UnitId = 1;
                        sls.Qty = 1;
                        sls.MoneyDiscount = 0;
                        sls.PercentDiscount = 0;
                    }
                }
            }

            using (var ctx = _context.Database.BeginTransaction())
            {
                try
                {
                    sales.SaleDate = sales.SaleDate != DateTime.MinValue ? sales.SaleDate.ToLocalTime() : DateTime.Now;
                    foreach (var item in sales.SaleLines)
                    {
                        item.Id = 0;
                        item.Product = null;
                        item.Unit = null;
                        item.Patient = null;

                        if (item.ProductId < 1)
                        {
                            item.ProductId = null;
                        }

                        if (item.ItemUsageIds.Count() > 0)
                        {
                            item.Product = null;
                            item.ProductId = null;
                        }

                        if (item.ProductId > 0)
                        {
                            item.Category = _context.Category.Where(x => x.Products.Any(y => y.Id == item.ProductId)).Select(x => x.Name).FirstOrDefault();
                        }
                    }


                    if (sales.Deposit > 0)
                    {
                        if (sales.ClientId == null)
                        {
                            return BadRequest("Please select client Id to use deposit");
                        }

                        var totalDeposit = _context.DepositTransaction.Where(x => x.ClientId == sales.ClientId)
                            .Sum(x => x.Credit - x.Debit);
                        if (sales.Deposit > totalDeposit)
                        {
                            return BadRequest("Current Client does not have enough deposit");
                        }

                        if (sales.Deposit > sales.TotalWithDiscountTaxSurcharge) {
                            return BadRequest($"Payment with Deposit can not exceed Total Price. {sales.Deposit.ToString("N0")} > {sales.TotalWithDiscountTaxSurcharge.ToString("N0")}.\n" +
                                $"Consider using Deposit form to return the deposit to client");
                        }
                    }

                    sales.CalculateRealPayment();

                    if (sales.Unpaid > 0)
                    {
                        sales.IsTracked = true;
                        sales.Note += "[Total unpaid: " + (sales.Unpaid).ToString("N2") + "]";
                    }

                    _context.Sale.Add(sales);
                    await _context.SaveChangesAsync();

                    foreach (var item in sales.SaleLines)
                    {
                        if (item.ItemUsageIds.Count() > 0)
                        {
                            foreach (var usId in item.ItemUsageIds)
                            {
                                await _context.Database.ExecuteSqlInterpolatedAsync($@"
                                    Update ItemUsage set SaleLineId = {item.Id}, TransferedToReceipt = 1
                                    where Id = {usId}
                                ");
                            }
                        }
                    }

                    // updating stock (not using trigger)
                    // updating UnitCost (works also for sub unit)
                    await updateStock(sales, _context);

                    //we need receiptCode from trigger
                    if (sales.Deposit > 0)
                    {
                        var dep = new DepositTransaction()
                        {
                            ClientId = sales.ClientId.Value,
                            Debit = sales.Deposit,
                            Credit = 0,
                            Note = "used in [" + sales.ReceiptCode + "]"
                        };

                        sales.DepositTransactions.Add(dep);
                    }
                    await _context.SaveChangesAsync();


                    // cash from sales is using CASH account not PETTY CASH account
                    ////updating cash in hand
                    //if (sales.Change > 0 || sales.Cash > 0)
                    //{
                    //    var cio = new CashInOut()
                    //    {
                    //        CashIn = sales.Cash,
                    //        CashOut = sales.Change,
                    //        SaleCode = sales.ReceiptCode,
                    //        SaleId = sales.Id,
                    //        Note = $"from [{sales.ReceiptCode}]"
                    //    };
                    //    await _context.CashInOut.AddAsync(cio);
                    //    await _context.SaveChangesAsync();
                    //}

                    if (sales.ClientId.HasValue)
                    {
                        sales.Client = _context.Client.FirstOrDefault(x => x.Id == sales.ClientId);


                        //if paying debt
                        var forDebts = sales.SaleLines.Where(x => x.DebtSaleId != null).ToList();
                        foreach (var item in forDebts)
                        {
                            await _context.Database.ExecuteSqlInterpolatedAsync($@"
                                Update Sale set SaleLineId = {item.Id}, SaleRef = ""Paid on receipt [{sales.ReceiptCode}]"" 
                                Where Id = {item.DebtSaleId};
                            ");
                        }
                    }

                    ctx.Commit();
                    //SubTotal and TotalCost are not refreshed
                    await _context.Entry(sales).ReloadAsync();

                    //prevent System.Text.Json.JsonException:
                    sales.SaleLine = null;
                    foreach (var item in sales.SaleLines)
                    {
                        item.DebtSale = null;
                        item.Sale = null;
                    }

                    return Ok(sales);
                }
                catch (Exception ex)
                {
                    ctx.Rollback();
                    _logger.LogError(ex.GetBaseException().Message, ex);
                    return BadRequest(ex.GetBaseException()?.Message);
                }
            }

        }

        // PUT: api/Sales/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSales([FromRoute] int id, [FromBody] SalesUpdateStatusModel data)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = await _context.Sale.FirstOrDefaultAsync(x => x.Id == id);
            if (model == null)
            {
                return BadRequest("Sales with spesified id was not found: " + id);
            }

            try
            {
                model.IsTracked = data.IsTracked;
                model.Note = data.Note;
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalesExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Sales/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSales([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var sales = await _context.Sale.FindAsync(id);
            if (sales == null)
            {
                return NotFound();
            }

            _context.Sale.Remove(sales);
            await _context.SaveChangesAsync();

            return Ok(sales);
        }

        private bool SalesExists(int id)
        {
            return _context.Sale.Any(e => e.Id == id);
        }
    }
}