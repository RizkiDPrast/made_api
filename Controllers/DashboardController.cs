using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using made_api.Data;
using made_api.Models;
using made_api.Classes;
using Microsoft.AspNetCore.Authorization;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing;

namespace made_api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = C.RoleAdmin)]
    public class DashboardController : _ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpContext _httpContext;
        private readonly ILogger<DashboardController> _logger;
        public DashboardController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<DashboardController> logger)
        {
            _context = context;
            _httpContext = httpContextAccessor.HttpContext;
            _logger = logger;
        }

        public async Task<IActionResult> SalesData(int year)
        {
            var sales = from s in _context.Sale
                        where s.SaleDate.Year == year
                        group s by s.SaleDate.Month into x
                        select new
                        {
                            Month = x.Key,
                            TotalCount = x.Count(),
                            UnpaidCount = x.Sum(t => t.Unpaid > 0 && t.SaleLineId == null ? 1 : 0),
                            TotalSales = x.Sum(y => y.Total),
                            TotalRevenue = x.Sum(y => y.TotalPayment),
                            TotalUnpaid = x.Sum(y => y.Unpaid),
                        };




            var cashOuts = await _context.CashInOut.Where(x => x.CreatedAt.Year == year)

            .GroupBy(x => x.CreatedAt.Month).Select(x => new
            {
                Month = x.Key,
                TotalCount = x.Count(),
                TotalCashOut = x.Sum(y => -(y.CashIn - y.CashOut))
            }).ToListAsync();
            var purchases = await _context.Purchase.Where(x => x.PurchaseDate.Year == year)
            .GroupBy(x => x.PurchaseDate.Month).Select(x => new
            {
                Month = x.Key,
                TotalCount = x.Count(),
                TotalPurchase = x.Sum(y => y.RealCost)
            }).ToListAsync();

            return Ok(new
            {
                sales,
                cashOuts,
                purchases
            });
        }

        public async Task<IActionResult> EmployeeActivityData(int year)
        {
            var vets = await (from t1 in _context.Vet
                              join t2 in _context.Signalement on t1.SignalementId equals t2.Id
                              where t2.TreatmentDate.Year == year
                              group new { t1, t2 } by new
                              {
                                  t2.TreatmentDate.Month,
                                  t1.ActionName,
                                  t1.User.UserName,
                                  t1.User.DisplayName
                              } into g
                              select new
                              {
                                  g.Key.ActionName,
                                  g.Key.Month,
                                  displayName = g.Key.DisplayName ?? g.Key.UserName,
                                  TotalCount = g.Count(),
                              }).ToListAsync();


            var assistants = await (from t1 in _context.Assistant
                                    join t2 in _context.Signalement on t1.SignalementId equals t2.Id
                                    where t2.TreatmentDate.Year == year
                                    group new { t1, t2 } by new
                                    {
                                        t2.TreatmentDate.Month,
                                        t1.User.UserName,
                                        t1.User.DisplayName
                                    } into g
                                    select new
                                    {
                                        g.Key.Month,
                                        displayName = g.Key.DisplayName ?? g.Key.UserName,
                                        TotalCount = g.Count(),
                                    }).ToListAsync();

            var groomers = await (from t1 in _context.Assistant
                                  join t2 in _context.Signalement on t1.SignalementId equals t2.Id
                                  where t2.TreatmentDate.Year == year
                                  group new { t1, t2 } by new
                                  {
                                      t2.TreatmentDate.Month,
                                      t1.User.UserName,
                                      t1.User.DisplayName
                                  } into g
                                  select new
                                  {
                                      g.Key.Month,
                                      displayName = g.Key.DisplayName ?? g.Key.UserName,
                                      TotalCount = g.Count(),
                                  }).ToListAsync();

            return Ok(new { 
                outpatient = vets.Where(x => x.ActionName == C.SignalementActions_Outpatient), 
                inpatient = vets.Where(x => x.ActionName == C.SignalementActions_Inpatient), 
                lab = vets.Where(x => x.ActionName == C.SignalementActions_Lab), 
                xray= vets.Where(x => x.ActionName == C.SignalementActions_Xray), 
                usg = vets.Where(x => x.ActionName == C.SignalementActions_Usg), 
                surgery = vets.Where(x => x.ActionName == C.SignalementActions_Surgery),
                assisting = assistants,
                grooming = groomers });
        }

        public async Task<IActionResult> GetSummaryActivity(DateTime date)
        {
            var fdate = date.ToLocalTime().Date;
            var tdate = fdate.AddDays(1).AddMilliseconds(-1);

            var vets = await _context.Vet.
                Where(x => x.Signalement.TreatmentDate >= fdate && x.Signalement.TreatmentDate <= tdate)
                .GroupBy(x => x.UserId)
                .Select(x => new { x.Key, Count = x.Count() })
                .ToListAsync();

            var assistants = await _context.Assistant.
Where(x => x.Signalement.TreatmentDate >= fdate && x.Signalement.TreatmentDate <= tdate)
.GroupBy(x => x.UserId)
.Select(x => new { x.Key, Count = x.Count() })
.ToListAsync();

            var groomers = await _context.Groomer.
    Where(x => x.Signalement.TreatmentDate >= fdate && x.Signalement.TreatmentDate <= tdate)
    .GroupBy(x => x.UserId)
    .Select(x => new { x.Key, Count = x.Count() })
    .ToListAsync();

            var users = await _context.Users.Include(x => x.Avatars).ToDictionaryAsync(x => x.Id, x => new { x.Id, Name = x.DisplayName ?? x.UserName, Avatar = x.Avatars == null ? null : x.Avatars?.FirstOrDefault()?.FileUri, x.RoleName });

            var model = new List<ActivitySummaryModel>();
            foreach (var user in vets)
            {
                var u = users.ContainsKey(user.Key) ? users[user.Key] : null;

                model.Add(new ActivitySummaryModel()
                {
                    Id = u?.Id ?? user.Key,
                    Name = u?.Name,
                    AvatarUri = u?.Avatar,
                    ActivityName = "Treatment",
                    Role = u?.RoleName,
                    Count = user.Count
                });
            }

            foreach (var user in assistants)
            {
                var u = users.ContainsKey(user.Key) ? users[user.Key] : null;

                model.Add(new ActivitySummaryModel()
                {
                    Id = u?.Id ?? user.Key,
                    Name = u?.Name,
                    AvatarUri = u?.Avatar,
                    ActivityName = "Assisting",
                    Role = u?.RoleName,
                    Count = user.Count
                });
            }

            foreach (var user in groomers)
            {
                var u = users.ContainsKey(user.Key) ? users[user.Key] : null;

                model.Add(new ActivitySummaryModel()
                {
                    Id = u?.Id ?? user.Key,
                    Name = u?.Name,
                    AvatarUri = u?.Avatar,
                    ActivityName = "Grooming",
                    Role = u?.RoleName,
                    Count = user.Count
                });
            }

            return Ok(model);
        }

        public async Task<IActionResult> ClientVisits(int year)
        {
            var visits = await _context.OnSite.Where(x => x.CreatedAt.Year == year)
            .GroupBy(x => x.CreatedAt.Month)
            .Select(x => new
            {
                Month = x.Key,
                Count = x.Count(),
                NewClient = (_context.Client.Where(y => y.CreatedAt.Year == year && y.CreatedAt.Month == x.Key).Count())
            }).ToListAsync();

            return Ok(visits);
        }

        public async Task<IActionResult> Insight(DateTime date)
        {
            var sales = await _context.Sale.Where(x => x.SaleDate.Year == date.Year && x.SaleDate.Month == date.Month).GroupBy(x => x.CreatedAt.Month).Select(x => new
            {
                Count = x.Count(),
                Total = x.Sum(y => y.Total)
            }).FirstOrDefaultAsync();

            var unpaids = await _context.Sale.Where(x => x.SaleDate.Year == date.Year && x.SaleDate.Month == date.Month)
                        .Where(x => x.Unpaid > 0 && x.SaleLineId == null).GroupBy(x => x.CreatedAt.Month).Select(x => new
                        {
                            Count = x.Count(),
                            Total = x.Sum(y => y.Unpaid)
                        }).FirstOrDefaultAsync();

            var purchases = await _context.Purchase.Where(x => x.PurchaseDate.Year == date.Year && x.PurchaseDate.Month == date.Month).GroupBy(x => x.CreatedAt.Month).Select(x => new
            {
                Count = x.Count(),
                Total = x.Sum(y => y.RealCost)
            }).FirstOrDefaultAsync();

            var cashOuts = await _context.CashInOut.Where(x => x.CashOut > 0 && x.CashIn < x.CashOut && !x.TransferToSales)
            .Where(x => x.CreatedAt.Year == date.Year && x.CreatedAt.Month == date.Month).GroupBy(x => x.CreatedAt.Month).Select(x => new
            {
                Count = x.Count(),
                Total = -(x.Sum(y => (y.CashIn - y.CashOut)))
            }).FirstOrDefaultAsync();

            var obj = new
            {
                sales,
                unpaids,
                purchases,
                cashOuts
            };

            return Ok(obj);
        }
        public async Task<IActionResult> TopCategories(DateTime date)
        {
            var model = await _context.SaleLine.Where(x => x.CreatedAt.Year == date.Year && x.CreatedAt.Month == date.Month)
            .GroupBy(x => x.Category)
            .Select(x => new
            {
                Category = x.Key,
                Count = x.Count(),
                Total = x.Sum(y => y.LineTotal)
            }).ToListAsync();

            return Ok(model);
        }

    }

    class ActivitySummaryModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string AvatarUri { get; set; }
        public string ActivityName { get; set; }
        public string Role { get; set; }
        public int Count { get; set; }
    }
}
