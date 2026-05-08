using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MyOfficeACPDController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MyOfficeACPDController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/MyOfficeACPD
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MyOfficeACPD>>> GetAll()
        {
            return await _context.MyOffice_ACPD.ToListAsync();
        }

        // GET: api/MyOfficeACPD/A001
        [HttpGet("{id}")]
        public async Task<ActionResult<MyOfficeACPD>> GetById(string id)
        {
            var item = await _context.MyOffice_ACPD.FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            return item;
        }

        // POST: api/MyOfficeACPD
        [HttpPost]
        public async Task<ActionResult<MyOfficeACPD>> Post(MyOfficeACPD item)
        {
            _context.MyOffice_ACPD.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = item.ACPD_SID }, item);
        }

        // PUT: api/MyOfficeACPD/A001
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, MyOfficeACPD item)
        {
            if (id != item.ACPD_SID)
            {
                return BadRequest();
            }

            _context.Entry(item).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/MyOfficeACPD/A001
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var item = await _context.MyOffice_ACPD.FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            _context.MyOffice_ACPD.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}