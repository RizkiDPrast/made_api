using made_api.Classes;
using made_api.Data;
using made_api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace made_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TotalSalesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public TotalSalesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] Pagination pager, DateTime? date, int? clientId)
        {
            pager.Normalize();

            var model = _db.TotalSale.AsQueryable();
            
            if (date != null) {
                date = date.Value.ToLocalTime().Date;
                model = model.Where(x => x.CreatedAt.Date == date);
            }

            if (clientId != null) {
                model = model.Where(x => x.ClientId == clientId);
            }

            if (pager.Filter != null)
            {
                var q = pager.Filter;
                model = model.Where(x =>
                x.Notes.Contains(q)
                );
            }

            if (!pager.SortByValidate(new[] { "Id", "ClientId", "Total", "Notes", "CreatedAt" }))
            {
                return BadRequest();
            }

            model = model.OrderBy($"{pager.SortBy ?? "ModifiedAt"} {pager.Sort}");

            if (!pager.ShowAllRows)
            {
                model = model.Skip(pager.Skip).Take(pager.Take);
            }

            pager.RowsNumber = await model.CountAsync();
            pager.Rows = await model.Cast<Object>().ToListAsync();

            pager.CustomValue = _db.TotalSale.Where(x => clientId == null || x.ClientId == clientId).Sum(x => x.Total);

            return Ok(pager);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var model = await _db.TotalSale.FindAsync(id);
            return Ok(model);
        }

        //[HttpPost]
        //public async Task<IActionResult> Post([FromBody] TotalSale model)
        //{

        //    model.OnSiteId = await OnSite.GenerateOnsiteFromClientIdIfRequired(model.ClientId, _db, DateTime.Now);
        //    _db.TotalSale.Add(model);
        //    var res = await _db.SaveChangesAsync();
            
        //    await Client.UpdateTotalSalesAsync(model.ClientId, _db);

        //    return Ok();
        //}

        //[HttpPut]
        //public async Task<IActionResult> Put([FromBody] TotalSale model)
        //{
        //    var ori = _db.TotalSale.FirstOrDefault(x => x.Id == model.Id);
        //    ori.Notes = model.Notes;
        //    ori.Total = model.Total;
        //    ori.CreatedAt = model.CreatedAt;

        //    ori.OnSiteId = await OnSite.GenerateOnsiteFromClientIdIfRequired(model.ClientId, _db, ori.CreatedAt);

        //    var res = await _db.SaveChangesAsync();
        //    await Client.UpdateTotalSalesAsync(model.ClientId, _db);
        //    return Ok(model);
        //}

        //[HttpDelete("{id}")]
        //[Authorize(Roles = C.RoleAdminVet)]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var model = await _db.TotalSale.FindAsync(id);
        //    _db.TotalSale.Remove(model);
        //    await _db.SaveChangesAsync();
        //    await Client.UpdateTotalSalesAsync(model.ClientId, _db);

        //    return Ok(model);
        //}
    }
}
