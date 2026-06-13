using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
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
    public class OnSitesController : ControllerBase
    {
        private readonly ILogger<OnSitesController> _logger;
        private readonly ApplicationDbContext _db;
        public OnSitesController(ILogger<OnSitesController> logger, ApplicationDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<IActionResult> Get()
        {
            // remove old onsites
            var dt = DateTime.Now.Date;
            var oldOs = await _db.OnSite.Where(x => x.CreatedAt < dt && x.PatientId == null).ToListAsync();
            foreach (var item in oldOs)
            {
                item.Deleted = true;
            }
            _db.SaveChanges();

            var os = await _db.OnSite.Include(x => x.OnsitePets).ThenInclude(x => x.Patient).Where(x => !x.Deleted && x.ClientId != null).Include(x => x.Client).ToListAsync();

            //var td = DateTime.Now;
            //foreach (var item in os.ToList())
            //{
            //    var pats = new List<object>();
            //    var patientTodays = await _db.Patient
            //        .Include(x => x.Avatars)
            //        .Where(x => x.ClientId == item.ClientId
            //    && x.Signalements.Any(y => y.VisitDate != null && y.VisitDate.Value.Year == td.Year && y.VisitDate.Value.Month == td.Month && y.VisitDate.Value.Day == td.Day)).ToListAsync();
            //    foreach (var p in patientTodays)
            //    {
            //        pats.Add(new
            //        {
            //            p.Id,
            //            p.AnimalTypeId,
            //            p.Name,
            //            p.DoB,
            //            p.Sex,
            //            Avatar = p.Avatar,

            //        });
            //        item.Patients = pats;
            //    }
            //}

            var osModel = os.Select(x => new OnSite()
            {
                Id = x.Id,
                ClientId = x.ClientId,
                PatientId = x.PatientId,
                QueueNumber = x.QueueNumber,

                Client = new Client(x.Client),
                Deleted = x.Deleted,
                CreatedAt = x.CreatedAt,
                Patients = x.OnsitePets.Select(y => new Patient(y.Patient)).ToList(),
                Room = x.Room,
                Remark = x.Remark,
                //OnsitePets = x.OnsitePets.Select(y => new OnsitePet(y)).ToList()
            });
            
            return Ok(osModel);
        }

        [HttpGet("boarding/count")]
        public async Task<IActionResult> GetBoardingCount()
        {
            var count = await _db.OnSite.Where(x => !x.Deleted && x.PatientId != null).CountAsync();

            return Ok(count);
        }

        [HttpGet("boarding")]
        public async Task<IActionResult> GetBoarding()
        {
            var os = await _db.OnSite.Where(x => !x.Deleted && x.PatientId != null).Include(x => x.Patient.Avatars).Include(x => x.Patient.Client).ToListAsync();

            var osModel = os.Select(x => new OnSite()
            {
                Id = x.Id,
                ClientId = x.ClientId,
                PatientId = x.PatientId,

                Patient = new Patient(x.Patient),
                Deleted = x.Deleted,
                CreatedAt = x.CreatedAt,
                Room = x.Room                
            });

            return Ok(osModel);
        }

        [HttpPost("boarding/{id}")]
        public async Task<IActionResult> PostBoarding([FromRoute] int id)
        {
            var cid = _db.Patient.Where(x => x.Id == id).Select(x => x.ClientId).FirstOrDefault();
            if (cid == 0)
            {
                return NotFound();
            }

            var osExisted = _db.OnSite.Where(x => !x.Deleted && x.PatientId == id).Count() > 0;
            if (osExisted)
            {
                return BadRequest("The patient is already in inpatient room");
            }

            var osId = OnSite.GetOpenOnSiteIdFromClient(cid, _db);
            var model = new OnSite()
            {
                PatientId = id,
                ClientId = null,
                OnSiteId = osId,
                Room = "boarding"
            };

            await _db.OnSite.AddAsync(model);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("ByClient")]
        public async Task<IActionResult> PostOnSiteByClient([FromBody] int clientId)
        {
            if (clientId == 0)
            {
                return BadRequest("Value can not be null");
            }

            if (!_db.Client.Any(x => x.Id == clientId))
            {
                return BadRequest("Client was not found");
            }

            var onSiteAlready = _db.OnSite.Any(x => !x.Deleted && x.ClientId == clientId);
            if (onSiteAlready)
            {
                return Ok();
            }
            var model = new OnSite()
            {
                ClientId = clientId,
                Room = "fd",
                Remark = null
            };
            model.GenerateEnqueueNumber(_db, DateTime.Now);

            _db.OnSite.Add(model);
            await _db.SaveChangesAsync();

            return Ok(model);
        }

        [HttpPost("ByPatients")]
        public async Task<IActionResult> PostOnSiteByPatients([FromBody] List<int> patientIds)
        {

            if (patientIds == null)
            {
                return BadRequest("Value can not be null");
            }

            List<Signalement> model = new List<Signalement>();
            var osId = await OnSite.GenerateOnsiteFromPatientIdsIfRequired(patientIds, _db, DateTime.Now) ?? 0;

            var osPets = _db.OnSitePet.Where(x => x.OnSiteId == osId).ToList();
            
            foreach (var item in osPets)
            {
                if (patientIds.Contains(item.Id))
                {
                    patientIds.Remove(item.Id);
                } else
                {
                    _db.OnSitePet.Remove(item);
                }
            }

            var pats = await _db.Patient.Include(x => x.AnimalType).AsNoTracking().Where(x => patientIds.Contains(x.Id)).ToListAsync();
            foreach (var pid in patientIds)
            {
                var pat = pats.FirstOrDefault(x => x.Id == pid);
                _db.OnSitePet.Add(new OnsitePet() { 
                    OnSiteId = osId,
                    PatientId = pid,
                    PetName = $"{pat.AnimalType} {pat.AnimalType.Name}"
                });
            }

            // add/update visiting date for signalement
            var td = DateTime.Now;
            var existedPids = await (from s in _db.Signalement
                                     where patientIds.Contains(s.PatientId)
                                     where s.VisitDate != null
                                     let vd = s.VisitDate.Value
                                     where vd.Year == td.Year && vd.Month == td.Month && vd.Day == td.Day
                                     select s.PatientId
                           ).ToListAsync();
            foreach (var item in patientIds.Where(x => !existedPids.Contains(x)))
            {
                model.Add(
                    new Signalement()
                    {
                        PatientId = item,
                        VisitDate = DateTime.Now,
                        TreatmentDate = DateTime.Now,
                        OnSiteId = osId
                    }
                    );
            }
            _db.Signalement.AddRange(model);
            _db.SaveChanges();

            return Ok(model);
        }

        [HttpPut]
        public async Task<IActionResult> ChangeRoom(OnSite model)
        {
            var ori = _db.OnSite.Find(model.Id);
            if (ori == null)
            {
                _logger.LogError("OnSite PUT ChangeRoom Error with id: " + ori.Id);
                return BadRequest("OnSite record was not found");
            }
            ori.Room = model.Room;
            ori.Remark = model.Remark;
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {

            var onSite = await _db.OnSite.FindAsync(id);
            if (onSite == null)
            {
                return NotFound();
            }

            onSite.Deleted = true; // keep history of onsite so flaged as deleted

            await _db.SaveChangesAsync();

            return Ok(new OnSite(onSite));
        }



    }
}
