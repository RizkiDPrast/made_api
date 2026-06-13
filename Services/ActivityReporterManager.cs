using DocumentFormat.OpenXml.Drawing.Charts;
using made_api.Controllers;
using made_api.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace made_api.Services
{
    public class ActivityReporterManager
    {
        ApplicationDbContext _context;
        IEmailService _mailService;
        public ActivityReporterManager(ApplicationDbContext db, IEmailService mailService)
        {
            _context = db;
            _mailService = mailService;
        }
        public async Task SendDailyReportActivitiesAsync()
        {

            var fdate = DateTime.Now.Date.AddDays(-1);
            var tdate = fdate.AddDays(1).AddMilliseconds(-1);

            var vets = _context.Vet
                .AsNoTracking().Include(x => x.Signalement).ThenInclude(x => x.Patient).ThenInclude(x => x.Client)
                .Where(x => x.Signalement.TreatmentDate >= fdate && x.Signalement.TreatmentDate <= tdate)
                .OrderBy(x => x.ActionName)
                .AsEnumerable()
                .GroupBy(x => x.UserId)
                .ToList();

            var assistants = _context.Assistant
                .AsNoTracking().Include(x => x.Signalement).ThenInclude(x => x.Patient).ThenInclude(x => x.Client)
                .Where(x => x.Signalement.TreatmentDate >= fdate && x.Signalement.TreatmentDate <= tdate)
                .AsEnumerable()
                .GroupBy(x => x.UserId)
                .ToList();

            var groomers = _context.Groomer
                .AsNoTracking().Include(x => x.Signalement).ThenInclude(x => x.Patient).ThenInclude(x => x.Client)
                .Where(x => x.Signalement.TreatmentDate >= fdate && x.Signalement.TreatmentDate <= tdate)
                .AsEnumerable()
                .GroupBy(x => x.UserId)
                .ToList();

            var users = await _context.Users.Where(x => x.Email != null).Include(x => x.Avatars).ToDictionaryAsync(x => x.Id);
            var atypes = await _context.AnimalType.ToDictionaryAsync(x => x.Id);

            var model = new Dictionary<ApplicationUser, List<DailyReportModel>>();
            foreach (var user in vets)
            {
                var u = users.ContainsKey(user.Key) ? users[user.Key] : null;

                if (u == null || u.Email == null) continue;

                if (!model.ContainsKey(u))
                {
                    model.Add(u, new List<DailyReportModel>());
                }

                var dic = model[u];
                
                foreach (var item in user)
                {
                    var signalement = item.Signalement;
                    var patient = signalement.Patient;
                    var client = patient.Client;

                    var type = atypes[patient.AnimalTypeId].Name;
                    var m = new DailyReportModel()
                    {
                        Activity = item.ActionName + " Treatment",
                        Client = client.Code + " " + client.Name,
                        Pet = type + " " + patient.Name,
                        Details = @$"Suhu: {signalement.Temp}°C | Berat: {signalement.Weight}KG",
                    };

                    if (!String.IsNullOrWhiteSpace(signalement.Anamnesis))
                    {
                        m.Details = $"\n{signalement.Anamnesis}";
                    }
                    if (!String.IsNullOrWhiteSpace(signalement.Diagnose))
                    {
                        m.Details = $"\n{signalement.Diagnose}";
                    }
                    if (!String.IsNullOrWhiteSpace(signalement.Treatment))
                    {
                        m.Details = $"\n{signalement.Treatment}";
                    }

                    dic.Add(m);
                }
            }

            foreach (var user in assistants)
            {
                var u = users.ContainsKey(user.Key) ? users[user.Key] : null;

                if (u == null || u.Email == null) continue;

                if (!model.ContainsKey(u))
                {
                    model.Add(u, new List<DailyReportModel>());
                }

                var dic = model[u];

                foreach (var item in user)
                {
                    var signalement = item.Signalement;
                    var patient = signalement.Patient;
                    var client = patient.Client;

                    var type = atypes[patient.AnimalTypeId].Name;
                    dic.Add(new DailyReportModel()
                    {
                        Activity = "Assisting",
                        Client = client.Code + " " + client.Name,
                        Pet = type + " " + patient.Name,
                        Details = @$"Suhu: {signalement.Temp}°C | Berat: {signalement.Weight}KG",
                    });
                }
            }

            foreach (var user in groomers)
            {
                var u = users.ContainsKey(user.Key) ? users[user.Key] : null;

                if (u == null || u.Email == null) continue;

                if (!model.ContainsKey(u))
                {
                    model.Add(u, new List<DailyReportModel>());
                }

                var dic = model[u];

                foreach (var item in user)
                {
                    var signalement = item.Signalement;
                    var patient = signalement.Patient;
                    var client = patient.Client;

                    var type = atypes[patient.AnimalTypeId].Name;
                    dic.Add(new DailyReportModel()
                    {
                        Activity = "Grooming",
                        Client = client.Code + " " + client.Name,
                        Pet = type + " " + patient.Name,
                        Details = @$"Suhu: {signalement.Temp}°C | Berat: {signalement.Weight}KG",
                    });
                }
            }

            foreach (var receipient in model)
            {
                var content = generateHtmlContent(receipient, fdate);

                var user = receipient.Key;
                if(user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd > fdate)
                {
                    continue;
                }
                await _mailService.Send(user.Email, user.DisplayName ?? user.UserName, "MPC DAILY REPORT", content, true);
            }
        }

        private string generateHtmlContent(KeyValuePair<ApplicationUser, List<DailyReportModel>> model, DateTime date)
        {
            var value = model.Value;

            var result = new StringBuilder();

            result.AppendLine($"Dear {model.Key.DisplayName ?? model.Key.UserName}");
            var ci = new CultureInfo("id-ID");
            result.AppendLine($"Berikut detail aktivitas harian anda pada {date.ToString("dddd, dd MMMM yyyy", ci)}:");
            result.AppendLine();
            result.AppendLine();

            result.Append($"<table cellspacing=\"0\" cellpadding=\"4\" rules=\"rows\" style=\"width:100%;color:#1f2240;background-color:#ffffff\"><thead style=\"100%;color:#ffffff;background-color:#1f2240;font-weight:bold\"><thead><tr><td>#</td><td>Activity</td><td>Client</td><td>Pet</td><td>Details</td><tr></thead>");
            result.Append("<tbody>");
            var i = 0;
            foreach (var item in value)
            {
                result.AppendLine($@"<tr>
<td style='vertical-align:baseline'>{++i}</td>
<td style='vertical-align:baseline'>{item.Activity}</td>
<td style='vertical-align:baseline'>{item.Client}</td>
<td style='vertical-align:baseline'>{item.Pet}</td><td>{item.Details.Replace("\n", "<br>")}</td><tr>");
            }
            result.Append("</tbody><table>");


            return result.ToString();
        }
    }

    public class DailyReportModel
    {

        public string Activity { get; set; }
        public string Client { get; set; }
        public string Pet { get; set; }
        public string Details { get; set; }
    }
}
