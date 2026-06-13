using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using made_api.Classes;
using made_api.Data;
using made_api.Models;

namespace made_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SignalementsController : ControllerBase
    {

        private readonly ApplicationDbContext _db;
        private readonly ILogger<SignalementsController> _log;

        public SignalementsController(ApplicationDbContext db, ILogger<SignalementsController> log)
        {
            _db = db;
            _log = log;
        }

        // [HttpGet]
        // public async Task<IActionResult> Index([FromQuery] Pagination pager)
        // {
        //     pager.Normalize();

        //     var model = _db.Signalement.AsQueryable();

        //     if (pager.Filter != null)
        //     {
        //         var q = pager.Filter;
        //         model = model.Where(x =>
        //         x.Name.Contains(q)
                   //|| x.Notes.Contains(q)
        //         );
        //     }

        //     model = model.OrderBy($@"{pager.SortBy ?? "ModifiedAt"} {pager.Sort}");

        //     pager.RowsNumber = await model.CountAsync();
        //     if (!pager.ShowAllRows)
        //     {
        //         model = model.Skip(pager.Skip).Take(pager.Take);
        //     }

        //     pager.Rows = await model.Cast<Object>().ToListAsync();

        //     return Ok(pager);
        // }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var model = await _db.Signalement.FindAsync(id);
            return Ok(model);
        }

        [HttpGet("bypatient/{id}")]
        public async Task<IActionResult> GetByPatient([FromRoute] int id)
        {
            var model = await _db.Signalement.Include(x => x.Vets).Include(x => x.Assistants).Include(x => x.Groomers).Where(x => x.PatientId == id)
            .ToListAsync();            
            return Ok(model);
        }

        [HttpGet("{id}/attachments")]
        public async Task<IActionResult> GetAttachments([FromRoute] int id)
        {
            var model = await _db.AppFile.Where(x => x.SignalementId == id).ToListAsync();
            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Signalement model)
        {
            if (model.VisitDate.HasValue) {
                model.VisitDate = model.VisitDate.Value.ToLocalTime();
                model.TreatmentDate = model.VisitDate.Value;
            } else
            {
                model.TreatmentDate = model.TreatmentDate.ToLocalTime();

            }


            _db.Signalement.Add(model);
            var res = await _db.SaveChangesAsync();            

            if (model.VisitDate.HasValue)
            {
                model.OnSiteId = await OnSite.GenerateOnsiteFromPatientIdsIfRequired(new List<int> { model.PatientId }, _db, model.VisitDate.Value.ToLocalTime());
                _db.SaveChanges();
            }

            return Ok(model);
        }

        [HttpPost("{id}/Attachments")]
        public async Task<IActionResult> PostFiles(int id, [FromForm] SignalementFileUploadModel file)
        {
            var model = _db.Signalement.FirstOrDefault(x => x.Id == id);
            var client = _db.Client.Where(x => x.Patients.Any(y => y.Signalements.Any(z => z.Id == model.Id))).Select(x => new { x.Code, x.Name }).FirstOrDefault();
            if (model == null) return NotFound();

            var maxSize = 10 * 1024 * 1024;
            if (file.File.Length > maxSize)
            {
                return BadRequest($"Please upload only file with size less than {(maxSize / 1024).ToString("N1")}  MB");
            }

            var accepts = @"\.(jpg|jpeg|png|docx|xlsx|ppt|mp4|3gp|pdf|txt|csv)$";
            if (!(new Regex(accepts, RegexOptions.IgnoreCase).IsMatch(file.File.FileName)))
            {
                return BadRequest($"Please upload only {accepts} file type");
            }

            var afile = new AppFile();
            var folder = $"{client.Code ?? "NA"}-{client.Name}";
            await afile.Store(file.File, file.Description, folder, Guid.NewGuid().ToString());
            model.AppFiles.Add(afile);
            await _db.SaveChangesAsync();

            return Ok(afile);
        }

        [HttpPut("visit-vital-signs")]
        public async Task<IActionResult> Put([FromBody] SignalementVisitModel model)
        {
            var ori = await _db.Signalement.Include(x => x.Patient).Include(x => x.Vets).Include(x => x.Assistants).Include(x => x.Groomers).FirstOrDefaultAsync(x => x.Id == model.Id);
            if (ori == null)
            {
                return NotFound();
            }

            using (var trx = _db.Database.BeginTransaction())
            {
                try
                {
                    ori.Update(model, _db);

                    if (model.VisitDate.HasValue)
                    {
                        ori.OnSiteId = await OnSite.GenerateOnsiteFromPatientIdsIfRequired(new List<int> { model.PatientId }, _db, model.VisitDate.Value.ToLocalTime());
                        _db.SaveChanges();
                    }

                    //var clinicFee = _db.ClinicFee.Where(x => x.SignalementId == ori.Id).FirstOrDefault();
                    //if (clinicFee != null)
                    //{
                    //    clinicFee.OnSiteId = ori.OnSiteId;

                    //    clinicFee.CreatedAt = model.TreatmentDate;
                    //    clinicFee.Fee = model.ClinicFee;
                    //    clinicFee.Notes = ori.Notes;
                    //}
                    //else {
                    //    clinicFee = new ClinicFee();
                    //    clinicFee.CreatedAt = model.TreatmentDate;
                    //    clinicFee.ClientId = ori.Patient.ClientId;
                    //    clinicFee.OnSiteId = ori.OnSiteId;

                    //    clinicFee.SignalementId = ori.Id;
                    //    clinicFee.Fee = ori.ClinicFee;
                    //    clinicFee.Notes = ori.Notes;

                    //    _db.ClinicFee.Add(clinicFee);
                    //    _db.SaveChanges();
                    //}

                    //var res = await _db.SaveChangesAsync();

                    await trx.CommitAsync();

                    return Ok(new Signalement(ori));

                }
                catch (Exception e)
                {
                    await trx.RollbackAsync();
                    _log.LogError(e, e.GetBaseException().Message);
                    return BadRequest(e.GetBaseException().Message);
                }
            }
        }

        [HttpPut("medical-record")]
        public async Task<IActionResult> PutMedicalRecord([FromBody] SignalementDataModel model)
        {
            var ori = await _db.Signalement.Include(x => x.Patient).Include(x => x.Vets).Include(x => x.Assistants).Include(x => x.Groomers).FirstOrDefaultAsync(x => x.Id == model.Id);
            if (ori == null)
            {
                return NotFound();
            }

             using (var trx = _db.Database.BeginTransaction())
            {
                try
                {
                    ori.Update(model, _db);

                    //var res = await _db.SaveChangesAsync();

                    await trx.CommitAsync();
                    return Ok(new Signalement(ori));

                }
                catch (Exception e)
                {
                    // TODO: uncomment this
                    // fix: Connection must be valid and open to rollback transaction
                    // await trx.RollbackAsync();
                    _log.LogError(e, e.GetBaseException().Message);
                    return BadRequest(e.GetBaseException().Message);
                }
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = C.RoleAdminVet)]
        public async Task<IActionResult> Delete(int id)
        {
            var aCount = _db.AppFile.Where(x => x.SignalementId == id).Count();
            if (aCount > 0)
            {
                return BadRequest($"Could not delete signalement data as it has {aCount} file(s) referencing it");
            }

            var model = await _db.Signalement.FindAsync(id);
         
            _db.Signalement.Remove(model);
            await _db.SaveChangesAsync();

            return Ok(model);
        }

        [HttpDelete("{signalementId}/Attachments/{id}")]
        [Authorize(Roles = C.RoleAdminVet)]
        public async Task<IActionResult> DeleteFile(int id, int signalementId)
        {
            var model = await _db.AppFile.FirstOrDefaultAsync(x => x.Id == id && x.SignalementId == signalementId);
            if (model == null)
            {
                return NotFound();
            }

            model.RemoveFile();
            _db.AppFile.Remove(model);
            await _db.SaveChangesAsync();

            return Ok(model);
        }
    }
}