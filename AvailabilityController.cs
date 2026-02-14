using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailwayReservation.Api.DTOs.Availability;
using RailwayReservation.Api.Services.Interfaces;

namespace RailwayReservation.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvailabilityController : ControllerBase
    {
        private readonly ICheckAvailabilityService _service;
        public AvailabilityController(ICheckAvailabilityService service) => _service = service;

        /// <summary>Check seats for a train on a date</summary>
        [HttpPost("check")]
        [AllowAnonymous]
        public async Task<IActionResult> Check([FromBody] CheckAvailabilityRequestDto dto)
        {
            var seats = await _service.GetAvailableSeatsAsync(dto.TrainId, dto.JourneyDate);
            return Ok(new { dto.TrainId, dto.JourneyDate, availableSeats = seats });
        }

        /// <summary>Insert/update availability snapshot (admin only)</summary>
        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Upsert([FromBody] CheckAvailabilityRequestDto dto, [FromQuery] int newSeats)
        {
            var seats = await _service.UpsertAvailabilityAsync(dto, newSeats);
            return Ok(new { dto.TrainId, dto.JourneyDate, availableSeats = seats });
        }
    }
}