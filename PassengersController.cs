using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailwayReservation.Api.DTOs.Passengers;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Services.Interfaces;
using System.Security.Claims;


namespace RailwayReservation.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PassengersController : ControllerBase
    {
        private readonly IPassengerService _passengerService;

        public PassengersController(IPassengerService passengerService)
        {
            _passengerService = passengerService;
        }

        // GET: /api/passengers
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<PassengerDto>>> GetAll()
        {
            var passengers = await _passengerService.GetAllAsync();

            var result = passengers.Select(p => new PassengerDto
            {
                Id = p.Id,
                Email = p.Email ?? "",
                Name = p.Name,
                Age = p.Age,
                Gender = p.Gender
            });

            return Ok(result);
        }

        // GET: /api/passengers/{id}
        // Allowed for Admin or the user himself
       
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<PassengerDto>> GetById(string id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && !string.Equals(currentUserId, id, StringComparison.Ordinal))
                return Forbid();

            var passenger = await _passengerService.GetByIdAsync(id);
            if (passenger is null) return NotFound();

            var dto = new PassengerDto
            {
                Id = passenger.Id,
                Email = passenger.Email ?? "",
                Name = passenger.Name,
                Age = passenger.Age,
                Gender = passenger.Gender
            };

            return Ok(dto);
        }

        // DELETE: /api/passengers/{id}
        // Admin only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string id)
        {
            var ok = await _passengerService.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}