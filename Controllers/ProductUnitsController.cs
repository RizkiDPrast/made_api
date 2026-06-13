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
    public class ProductUnitsController : ControllerBase
    {

        private readonly ApplicationDbContext _db;

        public ProductUnitsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var model = await _db.ProductUnit.FirstOrDefaultAsync(x => x.Id == id);
            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ProductUnit model)
        {
            var baseUnitId = _db.Product.Where(x => x.Id == model.ProductId).Select(x => x.UnitId).FirstOrDefault();
            model.BaseUnitId = baseUnitId;
            if (_db.ProductUnit.Where(x => x.UnitId == model.Id && x.BaseUnitId == model.BaseUnitId).Any())
            {
                throw new Exception($"Duplicate sub unit is detected. {model.UnitName}");
            }
            _db.ProductUnit.Add(model);
            var res = await _db.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] ProductUnit model)
        {
            _db.Entry<ProductUnit>(model).State = EntityState.Modified;
            var res = await _db.SaveChangesAsync();
            return Ok(model);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = C.RoleAdminFinance)]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _db.ProductUnit.FindAsync(id);
            _db.ProductUnit.Remove(model);
            await _db.SaveChangesAsync();

            return Ok(model);
        }
    }
}