using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Data;
using made_api.Models;

namespace made_api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        private readonly ApplicationDbContext _db;

        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext db)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _db = db;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> LoginState()
        {
            // we use [Authorize] attribute: if the request can reach here,  user is already logged in

            var id = User.FindFirst(ClaimTypes.NameIdentifier).Value;
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var roles = await _userManager.GetRolesAsync(user);

            if (user.BlockUser)
            {
                return Unauthorized("Please contact admin");
            }

            var avatars = _db.AppFile.Where(x => x.AvatarUserId == user.Id);
            user.Avatars = avatars.ToList();
            if (user.BlockUser)
            {
                await _signInManager.SignOutAsync();
                return StatusCode(401);
            }

            var t = Startup.Host;
            return Ok(new
            {
                id = id,
                userName = user.UserName,
                email = user.Email,
                displayName = user.DisplayName,
                avatar = user.Avatar != null ? new AppFile(user.Avatar) : null,
                role = roles.FirstOrDefault(),
                roleName = user.RoleName,
                t = t
            });
        }


        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {

            //var user = await _userManager.FindByNameAsync(model.UserName);
            var user = await _db.Users.FirstOrDefaultAsync(x => x.UserName == model.UserName);
            if (user == null) return NotFound();

            if (user.BlockUser)
            {
                await _signInManager.SignOutAsync();
                return StatusCode(401, "Your account is locked. Please contact admin");
            }

            if (user.LockoutEnabled && user.LockoutEnd.HasValue)
            {
                if (user.LockoutEnd.Value > DateTime.UtcNow)
                {
                    await _signInManager.SignOutAsync();
                    return StatusCode(401, "Your account is locked. Please contact admin");
                }
                else
                {
                    user.LockoutEnd = null;
                    await _db.SaveChangesAsync();
                }
            }

            IList<string> roles = null;
            // make sure to use Authentication middleware: app.UseAuthentication(); in startup
            var isLoggedin = _signInManager.IsSignedIn(User);
            if (isLoggedin)
            {
                if (User.FindFirst(ClaimTypes.NameIdentifier)?.Value != model.UserName)
                {
                    await _signInManager.SignOutAsync();
                }
                else
                {
                    roles = await _userManager.GetRolesAsync(user);
                    return Ok(new { id = user.Id, userName = user.UserName, email = user.Email, role = roles.FirstOrDefault() });
                }
            };

            // checking isrequireemail / phone and account confirmation
            // var ok = await _signInManager.CanSignInAsync(user);
            // if (!ok) return BadRequest("Please contact admin");

            // on succeded, auth cookie will be generated
            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe ?? false, true);

            if (result.IsLockedOut) return BadRequest("You account is temporary locked as the system detected that You have inputted wrong password many times.");
            if (!result.Succeeded) return BadRequest("Invalid username or password");

            roles = await _userManager.GetRolesAsync(user);
            return Ok(new { id = user.Id, userName = user.UserName, email = user.Email, role = roles.FirstOrDefault() });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // clearing auth cookies
            await _signInManager.SignOutAsync();
            return Ok();
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateDetails([FromForm] AuthUserEditViewModel model)
        {
            var userName = User.Identity.Name;
            var ori = _db.Users.Include(x => x.Avatars).FirstOrDefault(x => x.UserName == userName);
            if (ori == null) return BadRequest("User was not found");

            if (!String.IsNullOrWhiteSpace(model.Password))
            {
                await _userManager.RemovePasswordAsync(ori);
                await _userManager.AddPasswordAsync(ori, model.Password);
            }

            ori.DisplayName = model.DisplayName;
            ori.Email = model.Email;

            if (model.File != null)
            {
                var maxSize = 1 * 1024 * 1024;
                var accepts = "jpg|jpeg|png";
                if (model.File.Length > maxSize || !(new Regex(accepts, RegexOptions.IgnoreCase).IsMatch(model.File.ContentType)))
                {
                    return BadRequest("Please upload only image with size less than " + (maxSize / 1024).ToString("N1") + " MB");
                }

                var afile = new AppFile();
                await afile.Store(model.File, userName, "avatars", userName + "_" + Guid.NewGuid().ToString());

                foreach (var old in ori.Avatars)
                {
                    old.RemoveFile();
                    // ori.Avatars.Remove(old);
                    _db.AppFile.Remove(old);
                }
                ori.Avatars.Add(afile);
            }

            var res = await _db.SaveChangesAsync();
            model.File = null;
            return Ok(model);
        }
    }
}