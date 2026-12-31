using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyRouteLogistics.Dtos;
using SkyRouteLogistics.Models;

namespace SkyRouteLogistics.Controllers
{
    [ApiController]
    [Route("api/flights")]
    public class FlightsApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FlightsApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/flights
        [HttpGet]
        public async Task<ActionResult<List<FlightDto>>> GetFlights()
        {
            return await _context.Flights
                .AsNoTracking()
                .OrderBy(f => f.FlightNumber)
                .Select(f => new FlightDto(
                    f.Id,
                    f.FlightNumber,
                    f.Departure,
                    f.Destination,
                    f.CargoContainers.Count,
                    f.CargoContainers.Sum(c => c.Weight)))
                .ToListAsync();
        }

        // GET: api/flights/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<FlightDetailDto>> GetFlight(int id)
        {
            var flight = await _context.Flights
                .AsNoTracking()
                .Include(f => f.CargoContainers)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (flight == null)
            {
                return NotFound();
            }

            var containers = flight.CargoContainers
                .OrderBy(c => c.ContainerCode)
                .Select(c => new ContainerDto(c.Id, c.ContainerCode, c.Weight, c.ContentDescription))
                .ToList();

            return new FlightDetailDto(flight.Id, flight.FlightNumber, flight.Departure, flight.Destination, containers);
        }
    }
}
