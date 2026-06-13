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
using System.Text.RegularExpressions;

namespace made_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PatientsController : ControllerBase
    {

        private readonly ApplicationDbContext _db;

        public PatientsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] Pagination pager, int? animalTypeId, Sex? sex)
        {
            pager.Normalize();

            var model = _db.Patient.Include(x => x.Client).AsQueryable();

            if (pager.Filter != null)
            {
                var q = pager.Filter;
                model = model.Where(x =>
                x.Name.Contains(q)
                || x.Notes.Contains(q)
                );
            }

            if (animalTypeId != null)
            {
                model = model.Where(x => x.AnimalTypeId == animalTypeId);
            }
            if (sex != null)
            {
                model = model.Where(x => x.Sex == sex);
            }

            if (!pager.SortByValidate(new[] { "Id", "animalTypeId", "Name", "Sex", "DoB", "ModifiedAt" }))
            {
                return BadRequest();
            }

            model = model.OrderBy($"{pager.SortBy ?? "ModifiedAt"} {pager.Sort}");

            pager.RowsNumber = await model.CountAsync();
            if (!pager.ShowAllRows)
            {
                model = model.Skip(pager.Skip).Take(pager.Take);
            }
            foreach (var item in model)
            {
                item.File = null;
                item.Client = new Client(item.Client);
                item.ClientId = item.Client.Id;
                item.ClientName = item.Client.Code + " - " + item.Client.Name;
                item.ClientId = item.Client.Id;
            }

            pager.Rows = await model.Cast<Object>().ToListAsync();

            return Ok(pager);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var model = await _db.Patient.Include(x => x.Avatars).Include(x => x.Client).FirstOrDefaultAsync(x => x.Id == id);
            model.Client = new Client(model.Client);
            return Ok(model);
        }

        [HttpGet("byclient")]
        public async Task<IActionResult> GetByClient(int clientid, DateTime? date, bool InPatientsOnly = false)
        {
            var model = _db.Patient
                .Include(x => x.Avatars)
                .Where(x => x.ClientId == clientid)
            .AsQueryable();

            if (date.HasValue || InPatientsOnly)
            {
                if (date.HasValue)
                {
                    date = date.Value.ToLocalTime();
                    var fDate = date.Value.Date;
                    var toDate = fDate.AddDays(1).AddMilliseconds(-1);

                    model = model
                        .Where(x => x.Signalements != null)
                        .Where(x => x.Signalements.Any(x => x.VisitDate >= fDate && x.VisitDate <= toDate));
                }

                if (InPatientsOnly)
                {
                    var osid = OnSite.GetOpenOnSiteIdFromClient(clientid, _db);
                    if (osid != null)
                    {
                        var vpid = _db.OnSitePet.Where(x => x.OnSiteId == osid).Select(x => x.PatientId).ToList();
                        foreach (var item in model)
                        {
                            if (vpid.Contains(item.Id))
                            {
                                item.InPatientsOnly = true;
                            }
                        }
                    }
                }
            }
            else {
                // used in on site queue

                //var today = DateTime.Now;
                //var fday = today.Date;
                //var lday = fday.AddDays(1).AddMilliseconds(-1);

                //var ids = model.Select(x => x.Id).ToArray();
                //var visitingTodays = _db.Signalement.Where(
                //    x => ids.Contains(x.PatientId)
                //    && x.VisitDate >= fday
                //    && x.VisitDate < lday
                //).GroupBy(x => x.PatientId).Select(x => x.Key).ToArray();

                var osid = OnSite.GetOpenOnSiteIdFromClient(clientid, _db);
                if (osid != null)
                {
                    var vpid = _db.OnSitePet.Where(x => x.OnSiteId == osid).Select(x => x.PatientId).ToList();
                    foreach (var item in model)
                    {
                        if (vpid.Contains(item.Id))
                        {
                            item.VisitingToday = true;
                        }
                    }
                }

                //foreach (var item in model)
                //{
                //    if (visitingTodays.Contains(item.Id))
                //    {
                //        item.VisitingToday = true;
                //    }
                //}
            }



            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] Patient model)
        {
            using (var trx = _db.Database.BeginTransaction())
            {
                var afile = new AppFile();
                try
                {
                    var patient = new Patient(model);
                    _db.Patient.Add(patient);
                    await _db.SaveChangesAsync();

                    //await Client.UpdateTotalPetsAsync(model.ClientId, _db);

                    if (model.File != null)
                    {
                        var maxSize = 1 * 1024 * 1024;
                        var accepts = "jpg|jpeg|png";
                        if (model.File.Length > maxSize || !(new Regex(accepts, RegexOptions.IgnoreCase).IsMatch(model.File.ContentType)))
                        {
                            return BadRequest("Please upload only image with size less than " + (maxSize / 1024).ToString("N1") + " MB");
                        }

                        var code = _db.Client.Where(x => x.Id == model.ClientId).Select(x => x.Code).First();
                        var atype = _db.AnimalType.Where(x => x.Id == model.AnimalTypeId).Select(x => x.Name).First();

                        await afile.Store(model.File, model.Name, $@"avatars\pets\{code}", $"{atype}-{model.Name}" + "_" + Guid.NewGuid().ToString());
                        patient.Avatars.Add(afile);
                        await _db.SaveChangesAsync();
                    }

                    model.Id = patient.Id;
                    model.Avatars = patient.Avatars;

                    await trx.CommitAsync();
                }
                catch (System.Exception)
                {

                    await trx.RollbackAsync();
                    afile.RemoveFile();
                    throw;
                }
            }
            model.File = null;
            return Ok(model);
        }



        [HttpPut]
        public async Task<IActionResult> Put([FromForm] Patient model)
        {
            var ori = _db.Patient.Include(x => x.Avatars).FirstOrDefault(x => x.Id == model.Id);
            if (ori == null) return BadRequest("Patient was not found");

            ori.Update(model);

            if (model.File != null)
            {
                var maxSize = 1 * 1024 * 1024;
                var accepts = "jpg|jpeg|png";
                if (model.File.Length > maxSize || !(new Regex(accepts, RegexOptions.IgnoreCase).IsMatch(model.File.ContentType)))
                {
                    return BadRequest("Please upload only image with size less than " + (maxSize / 1024).ToString("N1") + " MB");
                }

                var afile = new AppFile();
                var code = _db.Client.Where(x => x.Id == model.ClientId).Select(x => x.Code).First();
                var atype = _db.AnimalType.Where(x => x.Id == model.AnimalTypeId).Select(x => x.Name).First();
                await afile.Store(model.File, model.Name, $@"avatars\pets\{code}", $"{atype}-{model.Name}" + "_" + Guid.NewGuid().ToString());

                foreach (var old in ori.Avatars)
                {
                    old.RemoveFile();
                    // ori.Avatars.Remove(old);
                    _db.AppFile.Remove(old);
                }
                ori.Avatars.Add(afile);
            }

            var res = await _db.SaveChangesAsync();
            //await Client.UpdateTotalPetsAsync(model.ClientId, _db);
            model.File = null;
            model.Avatars = ori.Avatars;
            return Ok(model);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = C.RoleAdminVet)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var model = await _db.Patient.FindAsync(id);
            _db.Patient.Remove(model);
            await _db.SaveChangesAsync();
            //await Client.UpdateTotalPetsAsync(model.ClientId, _db);

            return Ok(model);
        }
    }
}