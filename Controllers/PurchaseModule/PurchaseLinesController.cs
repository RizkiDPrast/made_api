using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using made_api.Data;

namespace made_api.Controllers.PurchaseModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseLinesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PurchaseLinesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/PurchaseLines
        [HttpGet]
        public IEnumerable<PurchaseLine> GetPurchaseLine()
        {
            return _context.PurchaseLine;
        }

        [HttpGet("{id}/PurchaseCode")]
        public async Task<IActionResult> GetPurchaseCode(int id)
        {
            var code = await _context.Purchase.Where(x=> x.PurchaseLines.Any(y => y.Id == id)).Select(x=> x.InvoiceNumber).FirstOrDefaultAsync();
            return Ok(code);
        }

        // GET: api/PurchaseLines/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPurchaseLine([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var purchaseLine = await _context.PurchaseLine.FindAsync(id);

            if (purchaseLine == null)
            {
                return NotFound();
            }

            return Ok(purchaseLine);
        }

        // PUT: api/PurchaseLines/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPurchaseLine([FromRoute] int id, [FromBody] PurchaseLine purchaseLine)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != purchaseLine.Id)
            {
                return BadRequest();
            }

            _context.Entry(purchaseLine).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PurchaseLineExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/PurchaseLines
        [HttpPost]
        public async Task<IActionResult> PostPurchaseLine([FromBody] PurchaseLine purchaseLine)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.PurchaseLine.Add(purchaseLine);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPurchaseLine", new { id = purchaseLine.Id }, purchaseLine);
        }

        // DELETE: api/PurchaseLines/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePurchaseLine([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var purchaseLine = await _context.PurchaseLine.FindAsync(id);
            if (purchaseLine == null)
            {
                return NotFound();
            }

            _context.PurchaseLine.Remove(purchaseLine);
            await _context.SaveChangesAsync();

            return Ok(purchaseLine);
        }

        private bool PurchaseLineExists(int id)
        {
            return _context.PurchaseLine.Any(e => e.Id == id);
        }
    }
}