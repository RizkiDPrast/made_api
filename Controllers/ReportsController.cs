using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Data;
using made_api.Classes;

namespace made_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {

        protected ApplicationDbContext _db;
        public ReportsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("visit")]
        public IActionResult GetVisit([FromQuery] DateTime date)
        {
            if (date == default(DateTime))
            {
                date = DateTime.Now;
            }
            date = date.ToLocalTime().Date;
            var os = _db.OnSite
            .Include(x => x.Client)
            .Include(x => x.TotalSales)
            .Include(x => x.Signalements).ThenInclude(x => x.Patient)
            .Include(x => x.Signalements).ThenInclude(x => x.Groomers)
            .Include(x => x.Signalements).ThenInclude(x => x.Assistants)
            .Include(x => x.Signalements).ThenInclude(x => x.Vets)
            //.Include(x => x.ClinicFees)
            .Include(x => x.InPatients).ThenInclude(x => x.Patient)
            .Where(x => x.ClientId != null)
            .Where(x => x.CreatedAt.Date == date)
            .OrderBy(x => x.Id)
            .ToList();

            var atypes = _db.AnimalType.AsNoTracking().Select(x => new { x.Id, x.Name }).ToDictionary(x => x.Id);
            var users = _db.Users.Select(x => new { x.Id, Name = x.DisplayName ?? x.UserName }).ToDictionary(x => x.Id);
            
            var model = new List<VisitModel>();
            var i = 0;
            foreach (var item in os)
            {
                var m = new VisitModel();
                m.Num = ++i;
                m.VisitDate = item.CreatedAt;
                //m.Remarks = item.Remark;
                //if (item.ClinicFees.Count > 0) {
                //    var arr = item.ClinicFees.ToArray();
                //    var str = new List<string>();
                //    for (int ix = 0; ix < arr.Count(); ix++)
                //    {
                //        var m1 = arr[ix];
                //        str.Add($"{m1.Fee.ToString("N2")} ({m1.Notes})");
                //    }
                //    m.ClinicFees = String.Join("\n", str);
                //}

                if (item.TotalSales.Count > 0)
                {
                    var arr = item.TotalSales.ToArray();
                    var str = new List<string>();
                    for (int ix = 0; ix < arr.Count(); ix++)
                    {
                        var m1 = arr[ix];
                        if (String.IsNullOrWhiteSpace(m1.Notes)) { 
                        str.Add($"{m1.Total.ToString("N2")} {m1.Notes})");
                        } else
                        {
                            str.Add($"{m1.Total.ToString("N2")}");
                        }
                    }
                    m.TotalSales = String.Join("\n", str);
                }

                m.ClientId = item.ClientId;
                m.Client = item.Client.Code + " - " + item.Client.Name;
                if (item.InPatients.Count() > 0)
                {
                    var arr = item.InPatients.ToArray();
                    var c = arr.Count();
                    var str = new List<string>();
                    for (int ix = 0; ix < c; ix++)
                    {
                        var m1 = arr[ix];
                        if (m1.Patient == null)
                        {
                            continue;
                        }
                        var type = atypes.ContainsKey(m1.Patient.AnimalTypeId) ? atypes[m1.Patient.AnimalTypeId].Name : "";
                        str.Add($"{type} {m1.Patient.Name}");
                    }
                    m.InPatients = String.Join("\n", str);
                }
              
                if (item.Signalements.Count > 0)
                {
                    var str = new List<string>();
                    foreach (var m1 in item.Signalements)
                    {
                        var type = atypes.ContainsKey(m1.Patient.AnimalTypeId) ? atypes[m1.Patient.AnimalTypeId].Name : "";

                        var vets = new List<string>();
                        var groomers = new List<string>();
                        var assistants = new List<string>();
                        
                        if (m1.Vets.Count > 0) {
                            foreach (var v in m1.Vets)
                            {
                                var mo = v.UserId != null ? (users.ContainsKey(v.UserId) ? "<q-badge class='q-badge bg-positive q-mr-xs'>" + 
                                    users[v.UserId].Name + "</q-badge>" : ""): "";
                                vets.Add(mo);
                            }
                        }

                        if (m1.Assistants.Count > 0)
                        {
                            foreach (var a in m1.Assistants)
                            {
                                var mo = a.UserId != null ? (users.ContainsKey(a.UserId) ? "<q-badge class='q-badge bg-warning q-mr-xs'>" +
users[a.UserId].Name + "</q-badge>" : "") : "";
                                assistants.Add(mo);
                            }
                        }

                        if (m1.Groomers.Count > 0)
                        {
                            foreach (var g in m1.Groomers)
                            {
                                var mo = g.UserId != null ? (users.ContainsKey(g.UserId) ? "<q-badge class='q-badge bg-accent q-mr-xs'>" +
users[g.UserId].Name + "</q-badge>" : "") : "";
                                groomers.Add(mo);
                            }
                        }

                        var temp = new List<string>();
                        temp.Add("<table class='q-markup-table q-table__container q-table__card q-table--vertical-separator q-table--flat q-table--bordered q-table--no-wrap'><thead>");
                        temp.Add($"<tr><th colspan='2'><b>{type} {m1.Patient.Name}</b></th></tr>");
                        temp.Add("</thead><tbody>");
                        if (vets.Count > 0) {
                            temp.Add($"<tr><th>Vets</th> <td>{String.Join(" ", vets)}</td>");
                        }
                        if (assistants.Count > 0)
                        {
                            temp.Add($"<tr><th>Assistants</th> <td>{String.Join(" ", assistants)}</td>");
                        }
                        if (groomers.Count > 0)
                        {
                            temp.Add($"<tr><td>Groomers</td> <td>{String.Join(" ", groomers)}</td>");
                        }
                        temp.Add("</tbody></table>");

                        str.Add(String.Join("", temp));
                    }
                    m.Signalements = String.Join("\n", str);
                }

                m.Id = item.Id;
                model.Add(m);
            }

            return Ok(model);
        }


        [HttpGet("activity")]
        public IActionResult GetActivities([FromQuery] DateTime date)
        {
            if (date == default(DateTime))
            {
                date = DateTime.Now;
            }
            date = date.ToLocalTime().Date;

            var vet = _db.Vet.Include(x => x.Signalement).ThenInclude(x => x.Patient).ThenInclude(x => x.Client).Where(x => x.Signalement.TreatmentDate.Year == date.Year && x.Signalement.TreatmentDate.Month == date.Month && x.Signalement.TreatmentDate.Day == date.Day).ToList();
            var ass = _db.Assistant.Include(x => x.Signalement).ThenInclude(x => x.Patient).ThenInclude(x => x.Client).Where(x => x.Signalement.TreatmentDate.Year == date.Year && x.Signalement.TreatmentDate.Month == date.Month && x.Signalement.TreatmentDate.Day == date.Day).ToList();
            var gro = _db.Groomer.Include(x => x.Signalement).ThenInclude(x => x.Patient).ThenInclude(x => x.Client).Where(x => x.Signalement.TreatmentDate.Year == date.Year && x.Signalement.TreatmentDate.Month == date.Month && x.Signalement.TreatmentDate.Day == date.Day).ToList();
            //var cfee = _db.ClinicFee.Where(x => x.CreatedAt.IsDateEqualsWith(date));
            //var sales = _db.TotalSale.Where(x => x.CreatedAt.IsDateEqualsWith(date));

            var uids = new HashSet<string>();
            foreach (var item in vet)
            {
                uids.Add(item.UserId);
            }
            foreach (var item in ass)
            {
                uids.Add(item.UserId);
            }
            foreach (var item in gro)
            {
                uids.Add(item.UserId);
            }

            var users = _db.Users.Where(x => uids.Contains(x.Id)).Select(x => new { x.Id, Name = x.DisplayName ?? x.UserName }).ToDictionary(x => x.Id);
            var atypes = _db.AnimalType.AsNoTracking().Select(x => new { x.Id, x.Name }).ToDictionary(x => x.Id);

            var model = new List<ActivityModel>();
            foreach (var item in vet)
            {
                var m = new ActivityModel();
                m.UserId = item.UserId;
                m.ClientId = item.Signalement.Patient.ClientId;
                m.ClientCode = item.Signalement.Patient.Client.Code;

                m.SignalementId = item.SignalementId;

                var pat = item.Signalement.Patient;
                m.PetId = pat.Id;
                m.Pet = (atypes.ContainsKey(pat.AnimalTypeId) ? atypes[pat.AnimalTypeId].Name : "") + " " + pat.Name + (pat.DoB.HasValue ? $" ({pat.Age})" : "");

                m.Employee = users.ContainsKey(item.UserId) ? users[item.UserId].Name : "N/A";

                var tot = vet.Where(x => x.SignalementId == item.SignalementId).Count();
                m.ClinicScore = (double)1 / tot;

                //m.ClinicFee = item.Signalement.ClinicFee;

                model.Add(m);
            }

            foreach (var item in ass)
            {
                var m = new ActivityModel();
                m.UserId = item.UserId;
                m.ClientId = item.Signalement.Patient.ClientId;
                m.ClientCode = item.Signalement.Patient.Client.Code;

                m.SignalementId = item.SignalementId;

                var pat = item.Signalement.Patient;
                m.PetId = pat.Id;
                m.Pet = (atypes.ContainsKey(pat.AnimalTypeId) ? atypes[pat.AnimalTypeId].Name : "") + " " + pat.Name + (pat.DoB.HasValue ? $" ({pat.Age})" : "");

                m.Employee = users.ContainsKey(item.UserId) ? users[item.UserId].Name : "N/A";

                var tot = ass.Where(x => x.SignalementId == item.SignalementId).Count();
                m.AssistanceScore = (double)1 / tot;

                //m.ClinicFee = item.Signalement.ClinicFee;

                model.Add(m);
            }

            foreach (var item in gro)
            {
                var m = new ActivityModel();
                m.UserId = item.UserId;
                m.ClientId = item.Signalement.Patient.ClientId;
                m.ClientCode = item.Signalement.Patient.Client.Code;

                m.SignalementId = item.SignalementId;

                var pat = item.Signalement.Patient;
                m.PetId = pat.Id;
                m.Pet = (atypes.ContainsKey(pat.AnimalTypeId) ? atypes[pat.AnimalTypeId].Name : "") + " " + pat.Name + (pat.DoB.HasValue ? $" ({pat.Age})" : "");

                m.Employee = users.ContainsKey(item.UserId) ? users[item.UserId].Name : "N/A";

                var tot = gro.Where(x => x.SignalementId == item.SignalementId).Count();
                m.GroomingScore = (double)1 / tot;

                //m.ClinicFee = item.Signalement.ClinicFee;

                model.Add(m);
            }

            return Ok(model);
        }

        [HttpGet("monthly-sales")]
        public IActionResult GetMonthlySales([FromQuery] DateTime date)
        {
            if (date == default(DateTime))
            {
                date = DateTime.Now;
            }

            // var sales = _db.sal


            return Ok();
        }



    }

    public class VisitModel
    {
        public int Num { get; set; }

        public int? ClientId { get; set; }
        public string Client { get; set; }
        //public string Remarks { get; set; }
        public string InPatients { get; set; }
        public string Signalements { get; set; }
        public string TotalSales { get; set; }
        public string ClinicFees { get; set; }
        public DateTime VisitDate { get; set; }

        public int Id { get; set; }
    }

    public class ActivityModel
    {
        public string UserId { get; set; }
        public int ClientId { get; set; }
        public int PetId { get; set; }
        public int SignalementId { get; set; }
        public string Employee { get; set; }

        public string ClientCode { get; set; }
        public string Pet { get; set; }
        public double ClinicScore { get; set; }
        public double AssistanceScore { get; set; }
        public double GroomingScore { get; set; }
        public decimal ClinicFee { get; set; }

    }
}