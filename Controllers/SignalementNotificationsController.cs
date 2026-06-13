using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Classes;
using made_api.Data;
using made_api.Models;
using DocumentFormat.OpenXml.InkML;

namespace made_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SignalementNotificationsController: ControllerBase
    {

        private readonly ApplicationDbContext _db;

        public SignalementNotificationsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] Pagination pager, bool? resolved = null)
        {
            pager.Normalize();

            var model = _db.SignalementNotification.AsNoTracking()
                .Include(x => x.Signalement).ThenInclude(x => x.Patient).ThenInclude(x => x.Client).AsQueryable();

            if (resolved != null) {
                model = model.Where(x => resolved == true ? x.ResolvedAt.HasValue : !x.ResolvedAt.HasValue);
            }

            if (pager.Filter != null)
            {
                var q = pager.Filter;
                model = model.Where(x =>
                x.Title.Contains(q)
                || x.Content.Contains(q)
                );
            }

            if (!pager.SortByValidate(new[] { "Id", "Title", "Content", "ModifiedAt" }))
            {
                return BadRequest();
            }

            model = model.OrderBy($"{pager.SortBy ?? "Id"} {pager.Sort ?? "desc"}");

 pager.RowsNumber = await model.CountAsync();
            if (!pager.ShowAllRows)
            {
                model = model.Skip(pager.Skip).Take(pager.Take);
            }


            var obj = new List<Object>();
            foreach (var item in model)
            {
                obj.Add(new SignalementNotification(item));
            }

            pager.Rows = obj;

            return Ok(pager);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var model = await _db.SignalementNotification
                .AsNoTracking()                
                .FirstOrDefaultAsync(x => x.Id == id);
            if (model == null) {
                model = new SignalementNotification();
            }

            var data = await _db.Signalement.AsNoTracking().Include(x => x.Patient).ThenInclude(x => x.Client)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            model.Signalement = new Signalement(data);

            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SignalementNotification model)
        {
            _db.SignalementNotification.Add(model);
            var res = await _db.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] SignalementNotification model)
        {
            _db.Entry<SignalementNotification>(model).State = EntityState.Modified;
            var res = await _db.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut("resolve/{id}")]
        public async Task<IActionResult> Resolve(int id)
        {
            var s = await _db.SignalementNotification.FindAsync(id);
            if(s == null)
            {
                return BadRequest($"Not found - {id}");
            }

            var name = "";
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                var user = _db.Users.Where(x => x.Id == userId).Select(x => new { x.Id, x.DisplayName, x.UserName }).FirstOrDefault();
                if (user != null)
                {
                    name = user.DisplayName ?? user.UserName;
                }
            }

            s.ResolvedAt = DateTime.Now;
            s.Status = String.IsNullOrWhiteSpace(name) ? "Done" : "Resolved by " + name;

            var res = await _db.SaveChangesAsync();
            return Ok(s);
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = C.RoleAdminFinance)]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _db.SignalementNotification.FindAsync(id);
            _db.SignalementNotification.Remove(model);
            await _db.SaveChangesAsync();

            return Ok(model);
        }
    }
}