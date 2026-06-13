using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Data;
using made_api.Models;
using Microsoft.AspNetCore.Authorization;
using made_api.Classes;
using System;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace made_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = C.RoleAdmin)]
    public class UsersController : ControllerBase
    {

        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _db = db;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] Pagination pager)
        {
            pager.Normalize();

            var model = _db.Users.Include(x => x.Avatars).AsQueryable();

            if (pager.Filter != null)
            {
                var q = pager.Filter;
                model = model.Where(x =>
                x.UserName.Contains(q)
                || x.Email.Contains(q)
                || x.DisplayName.Contains(q)
                );
            }

            if (!pager.SortByValidate(new[] { "UserName", "Email", "DisplayName" }))
            {
                return BadRequest();
            }

            model = model.OrderBy($"{pager.SortBy ?? "RoleName"} {pager.Sort}");

            pager.RowsNumber = await model.CountAsync();
            if (!pager.ShowAllRows)
            {
                model = model.Skip(pager.Skip).Take(pager.Take);
            }
            var obj = new List<object>();
            foreach (var item in model.ToList())
            {
                if (item.LockoutEnd.HasValue)
                {
                    item.LockoutEnd = item.LockoutEnd.Value;
                }
                obj.Add(item);
            }

            pager.Rows = obj;

            return Ok(pager);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> Get(string id)
        {
            var model = await _db.Users.Include(x => x.Avatars).Where(x => x.Id == id).Select(x => new
            {
                x.Id,
                x.UserName,
                x.BlockUser,
                x.DisplayName,
                x.RoleName,
                x.Avatar,
                x.Email
            }).FirstOrDefaultAsync();
            // var roles = await _userManager.GetRolesAsync(model);
            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] AppUserCreateViewModel model)
        {
            using (var trx = _db.Database.BeginTransaction())
            {
                var afile = new AppFile();
                try
                {
                    var user = new ApplicationUser(model);
                    // _db.Users.Add(user);
                    await _userManager.CreateAsync(user, model.Password);

                    await _db.SaveChangesAsync();
                    if (!String.IsNullOrWhiteSpace(user.RoleName))
                    {
                        var role = await _roleManager.FindByNameAsync(user.RoleName);
                        if (role == null)
                        {
                            return BadRequest($"Role {user.RoleName} does not exists");
                        }
                        await _userManager.AddToRoleAsync(user, model.RoleName);
                    }

                    if (model.File != null)
                    {
                        var maxSize = 1 * 1024 * 1024;
                        var accepts = "jpg|jpeg|png";
                        if (model.File.Length > maxSize || !(new Regex(accepts, RegexOptions.IgnoreCase).IsMatch(model.File.ContentType)))
                        {
                            return BadRequest("Please upload only image with size less than " + (maxSize / 1024).ToString("N1") + " MB");
                        }

                        await afile.Store(model.File, model.UserName, "avatars", model.UserName + "_" + Guid.NewGuid().ToString());
                        user.Avatars.Add(afile);
                        await _db.SaveChangesAsync();
                    }

                    await trx.CommitAsync();
                }
                catch (System.Exception err)
                {
                    await trx.RollbackAsync();
                    afile.RemoveFile();
                    throw err;
                }
            }
            model.File = null;
            return Ok(model);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromForm] AppUserEditViewModel model)
        {
            var ori = _db.Users.Include(x => x.Avatars).FirstOrDefault(x => x.Id == model.Id);
            if (ori == null) return BadRequest("User was not found");

            if (ori.RoleName != model.RoleName)
            {
                if (!string.IsNullOrWhiteSpace(ori.RoleName))
                {
                    await _userManager.RemoveFromRoleAsync(ori, ori.RoleName);
                }
                await _userManager.AddToRoleAsync(ori, model.RoleName);
                ori.RoleName = model.RoleName;
            }

            ori.UserName = model.UserName;
            ori.DisplayName = model.DisplayName;
            ori.Email = model.Email;
            ori.BlockUser = model.BlockUser;
            ori.RoleName = model.RoleName;

            if (model.File != null)
            {
                var maxSize = 1 * 1024 * 1024;
                var accepts = "jpg|jpeg|png";
                if (model.File.Length > maxSize || !(new Regex(accepts, RegexOptions.IgnoreCase).IsMatch(model.File.ContentType)))
                {
                    return BadRequest("Please upload only image with size less than " + (maxSize / 1024).ToString("N1") + " MB");
                }

                var afile = new AppFile();
                await afile.Store(model.File, model.UserName, "avatars", model.UserName + "_" + Guid.NewGuid().ToString());

                foreach (var old in ori.Avatars)
                {
                    old.RemoveFile();
                    // ori.Avatars.Remove(old);
                    _db.AppFile.Remove(old);
                }
                ori.Avatars.Add(afile);
            }

            var res = await _db.SaveChangesAsync();

            if (!String.IsNullOrWhiteSpace(model.Password))
            {
                await _userManager.RemovePasswordAsync(ori);
                await _userManager.AddPasswordAsync(ori, model.Password);
            }

            model.File = null;
            return Ok(model);
        }

        [HttpPut("removeLockout/{id}")]
        public async Task<ActionResult> RemoveLockout([FromRoute] string id)
        {
            var model = await _userManager.FindByIdAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            model.LockoutEnd = null;
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] string newPassword, string currentPassword)
        {
            var model = await _userManager.FindByNameAsync(User.Identity.Name);
            var res = await _userManager.ChangePasswordAsync(model, currentPassword, newPassword);
            if (!res.Succeeded)
            {
                return BadRequest(res.Errors.FirstOrDefault());
            }
            return Ok();
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = C.RoleAdmin)]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {
            var model = await _db.Users.FindAsync(id);
            model.BlockUser = true;
            await _db.SaveChangesAsync();

            return Ok(model);
        }
    }
}