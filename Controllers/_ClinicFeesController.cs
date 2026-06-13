//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using System.Security.Claims;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using made_api.Classes;
//using made_api.Data;
//using made_api.Models;

//namespace made_api.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize]
//    public class ClinicFeesController : ControllerBase
//    {

//        private readonly ApplicationDbContext _db;

//        public ClinicFeesController(ApplicationDbContext db)
//        {
//            _db = db;
//        }

//        [HttpGet]
//        public async Task<IActionResult> Index([FromQuery] Pagination pager, DateTime? date, int? clientId)
//        {
//            pager.Normalize();

//            var model = _db.ClinicFee.AsQueryable();

//            if (date != null)
//            {
//                date = date.Value.ToLocalTime().Date;
//                model = model.Where(x => x.CreatedAt.Date == date);
//            }

//            if (clientId != null) {
//                model = model.Where(x => x.ClientId == clientId);
//            }

//            if (pager.Filter != null)
//            {
//                var q = pager.Filter;
//                model = model.Where(x =>
//                x.Notes.Contains(q)
//                );
//            }

//            if (!pager.SortByValidate(new[] { "Id", "ClientId", "ClinicFee", "ModifiedAt" }))
//            {
//                return BadRequest();
//            }

//            model = model.OrderBy($"{pager.SortBy ?? "ModifiedAt"} {pager.Sort}");

//            if (!pager.ShowAllRows)
//            {
//                model = model.Skip(pager.Skip).Take(pager.Take);
//            }

//            pager.RowsNumber = await model.CountAsync();
//            pager.Rows = await model.Cast<Object>().ToListAsync();

//            return Ok(pager);
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> Get(int id)
//        {
//            var model = await _db.ClinicFee.FindAsync(id);
//            return Ok(model);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Post([FromBody] ClinicFee model)
//        {
//            _db.ClinicFee.Add(model);
//            var res = await _db.SaveChangesAsync();
//            return Ok(model);
//        }

//        [HttpPut]
//        public async Task<IActionResult> Put([FromBody] ClinicFee model)
//        {
//            var ori = _db.ClinicFee.FirstOrDefault(x => x.Id == model.Id);
//            ori.Fee = model.Fee;
//            ori.Notes = model.Notes;

//            var res = await _db.SaveChangesAsync();
//            return Ok(model);
//        }

//        [HttpDelete("{id}")]
//        [Authorize(Roles = C.RoleAdminVet)]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var model = await _db.ClinicFee.FindAsync(id);
//            _db.ClinicFee.Remove(model);
//            await _db.SaveChangesAsync();

//            return Ok(model);
//        }
//    }
//}