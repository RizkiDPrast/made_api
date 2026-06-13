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

namespace made_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AnimalTypesController : ControllerBase
    {

        private readonly ApplicationDbContext _db;

        public AnimalTypesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] Pagination pager)
        {
            pager.Normalize();

            var model = _db.AnimalType.AsQueryable();

            if (pager.Filter != null)
            {
                var q = pager.Filter;
                model = model.Where(x =>
                x.Name.Contains(q)
                );
            }

            if (!pager.SortByValidate(new[] { "Id", "Name", "ModifiedAt" }))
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

            return Ok(pager);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var model = await _db.AnimalType.FindAsync(id);
            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AnimalType model)
        {
            _db.AnimalType.Add(model);
            var res = await _db.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] AnimalType model)
        {
            _db.Entry<AnimalType>(model).State = EntityState.Modified;
            var res = await _db.SaveChangesAsync();
            return Ok(model);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = C.RoleAdminVet)]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _db.AnimalType.FindAsync(id);
            _db.AnimalType.Remove(model);
            await _db.SaveChangesAsync();

            return Ok(model);
        }
    }
}