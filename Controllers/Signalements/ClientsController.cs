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
using Microsoft.Extensions.Logging;

namespace made_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientsController : ControllerBase
    {

        private readonly ApplicationDbContext _db;
        private readonly ILogger<ClientsController> _logger;
        public ClientsController(ApplicationDbContext db, ILogger<ClientsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] Pagination pager, string code = null, int? animalTypeId = null, string petName = null)
        {
            pager.Normalize();

            var model = _db.Client.Include(x => x.Patients).AsQueryable();

            if (pager.Filter != null)
            {
                var q = pager.Filter;
                model = model.Where(x =>
                x.Name.Contains(q)
                || x.Notes.Contains(q)
                || x.Code.Contains(q)
                || x.WaPhone.Contains(q)
                || x.OtherPhones.Contains(q)
                || x.IcNumber.Contains(q)
                || x.Address.Contains(q)
                || x.Email.Contains(q)
                );
            }

            if (code != null)
            {
                model = model.Where(x => x.Code.Contains(code));
            }

            if (animalTypeId != null) {
                model = model.Where(x => x.Patients.Any(y => y.AnimalTypeId == animalTypeId));
            }

            if (petName != null)
            {
                model = model.Where(x => x.Patients.Any(y => y.Name.Contains(petName)));
            }

            if (!pager.SortByValidate(new[] { "Id", "Code", "Notes", "WaPhone", "OtherPhones", "Address", "Email", "IcNumber", "Email", "Name", "TotalSales", "TotalPets", "CreatedAt", "ModifiedAt" }))
            {
                return BadRequest();
            }

            model = model.OrderBy($"{pager.SortBy ?? "ModifiedAt"} {pager.Sort}");
            pager.RowsNumber = await model.CountAsync();

            if (!pager.ShowAllRows)
            {
                model = model.Skip(pager.Skip).Take(pager.Take);
            }

            var obj = new List<object>();
            foreach (var item in model.ToList())
            {
                obj.Add(new Client(item));
            }

            pager.Rows = obj;

            return Ok(pager);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            var model = await _db.Client.FindAsync(id);
            model.ActiveOnSite = await _db.OnSite.Where(x => x.ClientId == model.Id && !x.Deleted).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
            if (model.ActiveOnSite != null)
            {
                model.ActiveOnSite = new OnSite(model.ActiveOnSite);
            }
            return Ok(model);
        }

        [HttpGet("validate/code")]
        public async Task<IActionResult> ValidateCode(string code, int? id)
        {
            if (String.IsNullOrWhiteSpace(code))
            {
                return Ok("Invalid params");
            }

            if (code == "-")
            {
                return Ok(true);
            }

            if (id < 0)
            {
                id = null;
            }
            try
            {
                var model = await _db.Client.Where(x => x.Code.Equals(code) && (id == null || x.Id != id.Value)).CountAsync();

                if (model > 0)
                {
                    return Ok("Code has been used.");
                }

                return Ok(true);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpGet("validate/icnumber")]
        public async Task<IActionResult> ValidateIcNumber(string icnumber, int? id)
        {
            if (String.IsNullOrWhiteSpace(icnumber))
            {
                return Ok("Invalid params");
            }
            if (id < 0)
            {
                id = null;
            }
            try
            {
                var model = await _db.Client.Where(x => x.IcNumber.Equals(icnumber) && (id == null || x.Id != id.Value)).CountAsync();

                if (model > 0)
                {
                    return Ok("IcNumber has been used.");
                }

                return Ok(true);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Client model)
        {
            if (String.IsNullOrWhiteSpace(model.Code) || model.Code == "-")
            {
                var prefix = model.Name.Count() > 1 ? model.Name.Substring(0,2).ToUpper() : "F" + model.Name[0].ToString().ToUpper();
                var lcode = (from c in _db.Client
                             where c.Code.Contains(prefix)
                             orderby c.Code.Length, c.Code descending
                             select c.Code)
                            .FirstOrDefault();
                if (lcode == null)
                {
                    lcode = prefix + "001";
                }
                else
                {
                    var nums = lcode.Substring(2);
                    int n = int.Parse(nums);
                    n++;
                    lcode = prefix + n.ToString().PadLeft(3, '0');
                }
                model.Code = lcode;
            }

            _db.Client.Add(model);
            var res = await _db.SaveChangesAsync();
            return Ok(model);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] Client model)
        {
            _db.Entry<Client>(model).State = EntityState.Modified;
            var res = await _db.SaveChangesAsync();
            return Ok(model);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = C.RoleAdmin)]
        public async Task<IActionResult> Delete(int id)
        {
            using (var con = _db.Database.BeginTransaction())
            {
                try
                {
                    var onSites = _db.OnSite.Where(x => x.ClientId == id);
                    _db.OnSite.RemoveRange(onSites);

                    var model = await _db.Client.FindAsync(id);
                    _db.Client.Remove(model);
                    await _db.SaveChangesAsync();

                    con.Commit();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.GetBaseException()?.Message, ex);
                    con.Rollback();
                    return BadRequest(ex.GetBaseException().Message);
                }

            }
            
            return Ok();
        }
    }
}