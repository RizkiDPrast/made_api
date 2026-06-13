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

namespace made_api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class SelectDatasController : ControllerBase
    {

        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public SelectDatasController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public IActionResult Users([FromQuery(Name = "roleNames[]")] List<string> roleNames = null)
        {
            var model = _userManager.Users
                .Where(x => !x.BlockUser);

            if (roleNames != null && roleNames.Count() > 0)
            {
                model = model.Where(x => roleNames.Contains(x.RoleName));
            }

            // if (vetsOnly.HasValue)
            // {
            // var vetOnly = vetsOnly.Value;
            // model = model.Where(x => vetOnly ? x.RoleName == C.RoleVet : x.RoleName != C.RoleVet);
            // foreach (var item in model.ToList())
            // {
            //     var hasVetRole = await _userManager.IsInRoleAsync(item, C.RoleVet);
            //     if (vetOnly && !hasVetRole)
            //     {
            //         model.Remove(item);
            //     }
            //     else if (!vetOnly && hasVetRole)
            //     {
            //         model.Remove(item);
            //     }
            // }
            // }
            return Ok(model);
        }

        public IActionResult Clients(string filter = "", int? take = 25, int? id = 0)
        {
            if (id > 0)
            {
                var oModel = _db.Client.FirstOrDefault(x => x.Id == id.Value);

                return Ok(oModel);
            }


            filter = !String.IsNullOrWhiteSpace(filter) ? filter.ToLower() : "";

            var list = new List<Client>();


            var model = _db.Client.Where(x =>
            filter == null || filter == "" || (
                x.Code.ToLower().StartsWith(filter)
                || x.Name.ToLower().Contains(filter)
            ))
            //.Select(x => new { x.CustomerID, x.CustomerVarID, x.CustomerName, x.Phone, x.Email })
            .OrderBy(x => x.Code)
            .Take(take.Value - 1).ToList();

            foreach (var item in model)
            {
                list.Add(new Client(item));
            }

            return Ok(list);
        }

        public IActionResult Suppliers(string filter = "", int? take = 5, int? id = 0)
        {
            filter = !String.IsNullOrWhiteSpace(filter) ? filter.ToLower() : "";

            var list = new List<Supplier>();

            if (id > 0)
            {
                var oModel = _db.Supplier.FirstOrDefault(x => x.Id == id.Value);
                if (oModel != null)
                {
                    list.Add(oModel);
                }
            }

            var model = _db.Supplier.Where(x =>
            filter == null || filter == "" || (
                x.Name.ToLower().Contains(filter)
            ))
            //.Select(x => new { x.CustomerID, x.CustomerVarID, x.CustomerName, x.Phone, x.Email })
            .OrderBy(x => x.Name)
            .Take(take.Value - 1).ToList();

            foreach (var item in model)
            {
                list.Add(item);
            }

            return Ok(list);
        }

        public IActionResult Products(string filter = "", int? take = 10, int? id = 0, bool inStockOnly = false)
        {
            filter = !String.IsNullOrWhiteSpace(filter) ? filter.ToLower() : "";
            var model = _db.Product
                .Include(x => x.ProductUnits)
                .Include(x => x.Category)
                .Where(x =>
            (id == 0 || x.Id == id) &&
            (!x.Discontinued) &&
            (!inStockOnly || (!x.TrackInventory || x.Qty > 0)) &&
            ((filter == null || filter == "") || (
                x.Sku.Contains(filter) ||
                x.Name.Contains(filter)
            ))
            )
            .OrderBy(x => x.Name)
            .Take(id > 0 ? 1 : take.Value).ToList()
            .Select(x => new
            {
                label = String.IsNullOrWhiteSpace(x.Sku) ? x.Name : x.Sku + " - " + x.Name,
                value = x.Id,
                x.Sku,
                x.Name,
                x.UnitId,
                x.Qty,
                x.PurchasingPrice,
                x.SellingPrice,
                x.Notes,
                x.Discount,
                x.DiscountPercent,
                categoryName = x.Category == null ? "" : x.Category.Name,
                // unitName = x.Unit.Name,
                x.ProductUnits,
                x.TrackInventory
            });
            return Ok(model);
        }

    }
}