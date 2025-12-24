using FlightAPI.Data;
using FlightAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlightAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightsController : ControllerBase
    {
        private readonly flightcontext _context;

        public FlightsController(flightcontext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult GetFlights()
        {
            return Ok(_context.flight.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetFlight(int id)
        {
            var flight = _context.flight.Find(id);
            if (flight == null)
                return NotFound();

            return Ok(flight);
        }

       
        [HttpPost]
        public IActionResult PostFlight([FromBody] Flight f)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.flight.Add(f);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetFlight), new { id = f.FlightId }, f);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFlight(int id, [FromBody] Flight f)
        {
            if (id != f.FlightId)
                return BadRequest();

            _context.Entry(f).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlight(int id)
        {
            var flight = await _context.flight.FindAsync(id);
            if (flight == null)
                return NotFound();

            _context.flight.Remove(flight);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
