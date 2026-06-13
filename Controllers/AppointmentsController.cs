using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Data;
using made_api.Classes;
using Microsoft.AspNetCore.Authorization;
using made_api.Models;

namespace made_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly ApplicationDbContext db;

        public AppointmentsController(ApplicationDbContext context)
        {
            db = context;
        }

        [HttpGet("GetCount")]
        public IActionResult GetAppCount([FromQuery] int? clientId)
        {
            var d1 = DateTime.Now.Date;
            var d2 = d1.AddHours(24 * 7); // show only appointments for the next 7 days
            var sql = db.Appointment.Where(x =>
                x.ConfirmedByClient == false
            );
            
            
            if(clientId.HasValue){
                sql = sql.Where(x => x.ClientId == clientId.Value);
            };

            var model = sql.Count(x => x.DueDate >= d1 && x.DueDate <= d2);

            return Ok(model);
        }

        [HttpGet("CalendarEvents")]
        public IActionResult GetEvent(DateTime? start, DateTime? end)
        {
            if (start == null || end == null || !end.HasValue)
            {
                return Ok(new object[0]);
            }

            var s = start.HasValue ? start.Value : DateTime.Now;
            s = s.ToLocalTime();

            var e = end.Value.ToLocalTime();



            var events = db.Appointment.Where(x => x.DueDate >= s && x.DueDate <= e)
                        .Include(x => x.AppointmentType)
                        .ToList()
                        .GroupBy(x => new { x.AppointmentType, x.DueDate, x.ConfirmedByClient }).Select(x => new EventViewModel()
                        {
                            id = x.Key.AppointmentType.Id,
                            backgroundColor = x.Key.AppointmentType.ColorCode,
                            IsConfirmed = x.Key.ConfirmedByClient,
                            start = x.Key.DueDate,
                            end = x.Key.DueDate,
                            title = x.Count() + " " + x.Key.AppointmentType.Name,
                            borderColor = x.Key.DueDate.IsWithinNext(7) && x.Any(y => !y.ConfirmedByClient) ? "red" : ""
                        })
                        .ToList();
            // foreach (var item in events.Where(x => x.IsConfirmed == false && x.start.IsWithinNext(7)))
            // {
            //     item.start = item.start;
            //     item.end = item.end.Value;
            //     item.borderColor = "red";
            // }


            return Ok(events);
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointmentAtDate([FromQuery] Pagination pager, DateTime date)
        {
            pager.Normalize();
            var model = db.Appointment.Include(x => x.Client).AsQueryable();

            if (pager.Filter != null)
            {
                var q = pager.Filter;
                model = model.Where(x =>
                x.Name.Contains(q)
                || (x.ClientId != null && x.Client.Code.Contains(q))
                || x.Note.Contains(q)
                || x.WaPhone.Contains(q)
                || x.OtherPhones.Contains(q)
                );
            }

            var d1 = date.Date.ToLocalTime();
            var d2 = d1.AddHours(24);
            model = model.Where(x => x.DueDate >= d1 && x.DueDate <= d2);

            if (!pager.SortByValidate(new[] { "Id", "Name", "waPhone", "otherPhones", "note", "dueDate" }))
            {
                return BadRequest();
            }

            model = model.OrderBy($"{pager.SortBy ?? "dueDate"} {pager.Sort}");
            foreach (var item in model.ToList())
            {
                item.DueDate = item.DueDate;
                item.DueDateEnd = item.DueDateEnd;
            }

            pager.RowsNumber = await model.CountAsync();
            
            if (!pager.ShowAllRows)
            {
                model = model.Skip(pager.Skip).Take(pager.Take);
            }
            
            pager.Rows = await model.Cast<Object>().ToListAsync();

            return Ok(pager);
        }


        // GET: api/Appointments
        // [HttpGet]
        // public IEnumerable<Appointment> GetAppointment()
        // {
        //     var model = db.Appointment.ToList();
        //     foreach (var item in model)
        //     {
        //         item.DueDate = item.DueDate;
        //     }
        //     return model;
        // }

        [HttpGet("ByClient")]
        public async Task<IActionResult> GetAppointmentByClientAsync([FromQuery] Pagination pager,int clientId, bool? showPast)
        {
            pager.Normalize();

            var model = db.Appointment.Where(x => x.ClientId == clientId);
            if(!showPast.HasValue || !showPast.Value){
                var d1 = DateTime.Now.Date.AddDays(-1);
                model = model.Where(x => x.DueDate > d1);
            }

            if(pager.Filter != null){
                var key = pager.Filter;
                model = model.Where(x => x.Note.Contains(key)
                    || (x.ClientId != null && (x.Client.Code.Contains(key) || x.Client.Name.Contains(key))
                    || x.Name.Contains(key)
                ));
            }

            model = model.OrderBy(x => x.DueDate);

            var count = model.Count();
            if(!pager.ShowAllRows){
                model = model.Skip(pager.Skip).Take(pager.Take);
            }

            var obj = await model.ToListAsync();
            foreach (var item in obj)
            {
                item.DueDate = item.DueDate;
            }

            pager.RowsNumber = count;
            pager.Rows = obj.Cast<object>().ToList();
            return Ok(pager);
        }


        // GET: api/Appointments/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAppointment([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var appointment = await db.Appointment.FindAsync(id);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.DueDate = appointment.DueDate;

            return Ok(appointment);
        }

        // PUT: api/Appointments/5
        [HttpPut]
        public async Task<IActionResult> PutAppointment([FromBody] Appointment appointment)
        {
            appointment.DueDate = appointment.DueDate.ToLocalTime();
            appointment.DueDateEnd = appointment.DueDateEnd.ToLocalTime();

            db.Entry(appointment).State = EntityState.Modified;

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }

            return NoContent();
        }

        // POST: api/Appointments
        [HttpPost]
        public async Task<IActionResult> PostAppointment([FromBody] Appointment appointment)
        {
            appointment.DueDate = appointment.DueDate.ToLocalTime();
            db.Appointment.Add(appointment);
            await db.SaveChangesAsync();
            appointment.DueDate = appointment.DueDate;
            return CreatedAtAction("GetAppointment", new { id = appointment.Id }, appointment);
        }

        // DELETE: api/Appointments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var appointment = await db.Appointment.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            db.Appointment.Remove(appointment);
            await db.SaveChangesAsync();

            return Ok(appointment);
        }

        private bool AppointmentExists(int id)
        {
            return db.Appointment.Any(e => e.Id == id);
        }
    }
}