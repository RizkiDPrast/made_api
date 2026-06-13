using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Data;

namespace made_api.Controllers.SalesModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleLinesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SaleLinesController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult GetSalesLinesBySales(int salesId)
        {
            return Ok(_context.SaleLine
                        .Include(x => x.Product)
                        .Include(x => x.Patient)
                        .Where(x => x.SaleId == salesId));
        }

        //// GET: api/SalesLines
        //[HttpGet]
        //public IEnumerable<SalesLine> GetSalesLine()
        //{
        //    return _context.SalesLine;
        //}

        //// GET: api/SalesLines/5
        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetSalesLine([FromRoute] int id)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    var salesLine = await _context.SalesLine.FindAsync(id);

        //    if (salesLine == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(salesLine);
        //}

        //// PUT: api/SalesLines/5
        //[HttpPut("{id}")]
        //public async Task<IActionResult> PutSalesLine([FromRoute] int id, [FromBody] SalesLine salesLine)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    if (id != salesLine.Id)
        //    {
        //        return BadRequest();
        //    }

        //    _context.Entry(salesLine).State = EntityState.Modified;

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //    }
        //    catch (DbUpdateConcurrencyException)
        //    {
        //        if (!SalesLineExists(id))
        //        {
        //            return NotFound();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return NoContent();
        //}

        //// POST: api/SalesLines
        //[HttpPost]
        //public async Task<IActionResult> PostSalesLine([FromBody] SalesLine salesLine)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    _context.SalesLine.Add(salesLine);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction("GetSalesLine", new { id = salesLine.Id }, salesLine);
        //}

        //// DELETE: api/SalesLines/5
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteSalesLine([FromRoute] int id)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    var salesLine = await _context.SalesLine.FindAsync(id);
        //    if (salesLine == null)
        //    {
        //        return NotFound();
        //    }

        //    _context.SalesLine.Remove(salesLine);
        //    await _context.SaveChangesAsync();

        //    return Ok(salesLine);
        //}

        private bool SalesLineExists(int id)
        {
            return _context.SaleLine.Any(e => e.Id == id);
        }
    }
}