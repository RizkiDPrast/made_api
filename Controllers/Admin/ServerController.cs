using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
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
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using made_api.Classes;
using made_api.Data;
using made_api.Models;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace made_api.Controllers.Admin
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = C.RoleAdmin)]
    public class ServerController : ControllerBase
    {

        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;
        private readonly IHostApplicationLifetime _lifetime;
        SignInManager<ApplicationUser> _signInManager;

        public ServerController(ApplicationDbContext db, IConfiguration config, SignInManager<ApplicationUser> signInManager, IHostApplicationLifetime lifetime)
        {
            _db = db;
            _config = config;
            _signInManager = signInManager;
            _lifetime = lifetime;
        }

        [HttpGet]
        public async Task<IActionResult> BackupDatabase()
        {
            var tempFile = Path.Combine(Path.GetTempPath(), "XINGAPP_" + Guid.NewGuid().ToString() + ".sql");
            var conStringArr = _config.GetConnectionString("DefaultConnection").Split(";");
            var dbName = "";
            var uid = "";
            var pwd = "";
            foreach (var item in conStringArr)
            {
                var a = item.Split("=");
                if (a.Length == 2)
                {
                    var key = a[0].ToLower();
                    if (key == "database")
                    {
                        dbName = a[1];
                    }
                    else if (key == "user")
                    {
                        uid = a[1];
                    }
                    else if (key == "password")
                    {
                        pwd = a[1];
                    }
                }
            }

            var cmd = $"-u {uid} -p{pwd} {dbName} -r {tempFile}";

            var p = new System.Diagnostics.Process();
            p.StartInfo.FileName = @"C:\xampp\mysql\bin\mysqldump.exe";
            p.StartInfo.CreateNoWindow = true;
            p.StartInfo.RedirectStandardError = true;
            p.StartInfo.RedirectStandardOutput = false;
            p.StartInfo.UseShellExecute = false;

            p.StartInfo.Arguments = cmd;
            p.Start();
            p.WaitForExit(5 * 60 * 1000);

            if (p.ExitCode != 0)
            {
                using (var s = p.StandardError)
                {
                    var errors = await s.ReadToEndAsync();
                    throw new Exception(errors);
                }
            }
            p.Close();



            if (!System.IO.File.Exists(tempFile))
            {
                return BadRequest($"An error occured while creating backup file on database {dbName}. Temp: {tempFile}");
            }

            var ms = new FileStream(tempFile, FileMode.Open);
            return File(ms, "text/plain", $"{DateTime.Now.ToString("yyyy-MM-dd_")}XING_DB_BACKUP.sql");
        }

        [HttpPost]
        public async Task<IActionResult> RestoreDatabase(IFormFile file)
        {
            var conStringArr = _config.GetConnectionString("DefaultConnection").Split(";");
            var dbName = "";
            var uid = "";
            var pwd = "";
            foreach (var item in conStringArr)
            {
                var a = item.Split("=");
                if (a.Length == 2)
                {
                    var key = a[0].ToLower();
                    if (key == "database")
                    {
                        dbName = a[1];
                    }
                    else if (key == "user")
                    {
                        uid = a[1];
                    }
                    else if (key == "password")
                    {
                        pwd = a[1];
                    }
                }
            }

            var tempFile = Path.Combine(Path.GetTempPath(), "XINGAPP_" + Guid.NewGuid().ToString() + ".sql");
            using (var fs = new FileStream(tempFile, FileMode.Create))
            {
                await file.CopyToAsync(fs);
                var cmd = $"C:\\xampp\\mysql\\bin\\mysql -u {uid} -p{pwd} {dbName} < {tempFile}";
                var batPath = Path.Combine(Path.GetTempPath(), $"XINGAPP_restore_{Guid.NewGuid().ToString()}.bat");
                using (var wr = new StreamWriter(batPath))
                {
                    await wr.WriteAsync(cmd);
                }

                var p = new System.Diagnostics.Process();
                p.StartInfo.FileName = batPath;
                // p.StartInfo.FileName = @"C:\Windows\System32\cmd.exe";
                // p.StartInfo.WorkingDirectory = @"C:\xampp\mysql\bin\";
                // p.StartInfo.Arguments = $"/K \"mysql -u {uid} -p{pwd} {dbName} < {tempFile}\"";



                // p.StartInfo.FileName = @"C:\xampp\mysql\bin\mysql.exe";
                // p.StartInfo.Arguments = $"-u {uid} -p{pwd} {dbName} < {tempFile}";
                // p.StartInfo.Arguments = $"/K -u {uid} -p{pwd}\n\ruse {dbName}\n\rsource {tempFile}";
                p.StartInfo.CreateNoWindow = true;
                p.StartInfo.RedirectStandardError = true;
                p.StartInfo.RedirectStandardOutput = false;
                p.StartInfo.UseShellExecute = false;

                List<String> errors = new List<string>();
                p.ErrorDataReceived += (sender, args) =>
                {
                    if (args.Data != null)
                    {
                        errors.Add(args.Data);
                    }
                };

                p.Start();
                p.WaitForExit(1 * 60 * 200);

                if (p.ExitCode != 0)
                {
                    if (errors.Count() > 0)
                    {
                        return BadRequest(String.Join("\n\r", errors));
                    }
                    else
                    {
                        return BadRequest("Unable to restore database");
                    }
                }
                p.Close();
                return Ok();
            }
        }

        [HttpGet]
        public IActionResult BackupFiles()
        {
            var path1 = Path.Combine(Environment.CurrentDirectory, "UploadedContent");
            var name = $"XINGAPP_{DateTime.Now.ToString("yyyy-MM-dd")}_{Guid.NewGuid().ToString()}.zip";
            var path2 = Path.Combine(Path.GetTempPath(), name);
            Directory.CreateDirectory(path1);
            ZipFile.CreateFromDirectory(path1, path2, CompressionLevel.Optimal, true);
            var ms = new FileStream(path2, FileMode.Open);
            return File(ms, "application/zip", name);
        }

        [HttpDelete]
        public async Task<IActionResult> TruncateDbAsync()
        {
            var basic = false;
            Microsoft.Extensions.Primitives.StringValues auth = Microsoft.Extensions.Primitives.StringValues.Empty;
            if (Request.Headers.TryGetValue("Authorization", out auth))
            {
                var token = auth.ToString().Trim();
                if (token.ToLower().IndexOf("basic") == 0)
                {
                    var arr = token.Split(" ");
                    if (arr.Length == 2)
                    {
                        var usrPwd = System.Text.UTF8Encoding.UTF8.GetString(Convert.FromBase64String(arr[1]));
                        var arg = usrPwd.Split(":");
                        if (arg.Length == 2)
                        {
                            var uname = arg[0];
                            var pwd = arg[1];
                            if (uname == User.Identity.Name)
                            {
                                var user = await _db.Users.FirstOrDefaultAsync(x => x.UserName == uname);
                                if (user != null)
                                {
                                    PasswordHasher<ApplicationUser> hasher = new PasswordHasher<ApplicationUser>();
                                    if (hasher.VerifyHashedPassword(user, user.PasswordHash, pwd) == PasswordVerificationResult.Success)
                                    {
                                        basic = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (!basic)
            {
                Response.Headers.Add("WWW-Authenticate", "Basic");
                return Unauthorized();
            }
            //TODO Clear authorization header
            // Response.Headers.Remove("WWW-Authenticate");
            // Request.Headers.Remove("Authorization");

            using (var trx = _db.Database.BeginTransaction())
            {
                try
                {

                    //--DELETE FROM { nameof(DefaultUserSalaryLine)};
                    //--DELETE FROM { nameof(CashAdvance)};
                    //--DELETE FROM {nameof(SalaryLine)};
                    //-- DELETE FROM { nameof(Salary)};
                    //--DELETE FROM {nameof(InPatientTreatmentBoard)};
                    //--DELETE FROM {nameof(InPatientTreatmentPlan)};
                    //--DELETE FROM {nameof(Configuration)};
                    //--DELETE FROM {nameof(FormCutiStaff)};
                    //--DELETE FROM {nameof(FormPasien)};
                    //--DELETE FROM {nameof(Commission)};
                    //--DELETE FROM {nameof(CommissionType)};

                    var tablesForTruncate = $@"
                DELETE FROM {nameof(SignalementNotification)}
                DELETE FROM {nameof(CashInOut)};
                DELETE FROM {nameof(DepositTransaction)};
                DELETE FROM {nameof(ItemUsage)};
                DELETE FROM {nameof(SaleLine)};
                DELETE FROM {nameof(Sale)};
                DELETE FROM {nameof(SalesManager)};
                DELETE FROM {nameof(StockOpnameData)};
                DELETE FROM {nameof(StockOpname)};
                DELETE FROM {nameof(StockJournal)};
                DELETE FROM {nameof(PurchaseLine)};
                DELETE FROM {nameof(Purchase)};
                DELETE FROM {nameof(Supplier)};
                DELETE FROM {nameof(ProductUnit)};
                DELETE FROM {nameof(Product)};
                DELETE FROM {nameof(Category)};
                DELETE FROM {nameof(Unit)};
                DELETE FROM {nameof(AppointmentType)};
                DELETE FROM {nameof(Appointment)};
                DELETE FROM {nameof(Vet)};
                DELETE FROM {nameof(Assistant)};
                DELETE FROM {nameof(Groomer)};

                DELETE FROM {nameof(TotalSale)};

                DELETE FROM {nameof(AppFile)};
                DELETE FROM {nameof(Signalement)};
                
                UPDATE {nameof(OnSite)} set {nameof(OnSite.OnSiteId)}= null;
                DELETE FROM {nameof(OnSite)};
                DELETE FROM {nameof(OnsitePet)};

                DELETE FROM {nameof(Patient)};
                DELETE FROM {nameof(AnimalType)};
                DELETE FROM {nameof(Client)}; 
            ";       
                    await _db.Database.ExecuteSqlRawAsync(tablesForTruncate.Replace("\'", ""));
                    trx.Commit();
                }
                catch (System.Exception)
                {
                    trx.Rollback();
                    throw;
                }
            }

            await _signInManager.SignOutAsync();
            _lifetime.StopApplication();


            return Ok();
        }

    }
}