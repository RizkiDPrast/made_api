using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using made_api.Classes;
using made_api.Data;
using made_api.Models;
using made_api.Services;

namespace made_api.Controllers.Admin
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = C.RoleAdmin)]
    public class ImportsController : ControllerBase
    {
        private readonly ILogger<ImportsController> _logger;
        private readonly ApplicationDbContext _db;
        private readonly ExcelManager _excelManager;
        private readonly IWebHostEnvironment _webHostEnv;
        public ImportsController(ILogger<ImportsController> logger, ApplicationDbContext db, ExcelManager excelManager, IWebHostEnvironment webHostEnv)
        {
            _logger = logger;
            _db = db;
            _excelManager = excelManager;
            _webHostEnv = webHostEnv;
        }

        [HttpPost]
        public async Task<IActionResult> Clients(IFormFile file)
        {
            // var files = new List<string>() { "customer1.xlsx", "customer2.xlsx" };
            // foreach (var item in files)
            // {
            //     var path = Path.Combine(_webHostEnv.ContentRootPath, "Files", "Input", item);
            //     var res = await _excelManager.ImportCustomersAsync(path);

            //     return Ok(res);
            // }
            var maxSize = 10 * 1024 * 1024;
            if (file.Length > maxSize)
            {
                return BadRequest($"Please upload only file with size less than {(maxSize / 1024).ToString("N1")}  MB");
            }

            var accepts = @"\.(xlsx)$";
            if (!new Regex(accepts, RegexOptions.IgnoreCase).IsMatch(file.FileName))
            {
                return BadRequest($"Please upload only {accepts} file type");
            }

            //var tempFile = Path.GetTempFileName();
            //return Ok(new{tempFile, name = file.Name, type = file.ContentType, size = file.Length});
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                var res = await _excelManager.ImportCustomersAsync(stream);
                return Ok(res);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Products(IFormFile file)
        {
            // var path = Path.Combine(_webHostEnv.ContentRootPath, "Files", "Input", "product.xlsx");
            // var res = await _excelManager.ImportProductsAsync(path);
            // return Ok(res);

            var maxSize = 10 * 1024 * 1024;
            if (file.Length > maxSize)
            {
                return BadRequest($"Please upload only file with size less than {(maxSize / 1024).ToString("N1")}  MB");
            }

            var accepts = @"\.(xlsx)$";
            if (!new Regex(accepts, RegexOptions.IgnoreCase).IsMatch(file.FileName))
            {
                return BadRequest($"Please upload only {accepts} file type");
            }

            //var tempFile = Path.GetTempFileName();
            //return Ok(new{tempFile, name = file.Name, type = file.ContentType, size = file.Length});
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                var res = await _excelManager.ImportProductsAsync(stream);
                return Ok(res);
            }
        }
    }
}
