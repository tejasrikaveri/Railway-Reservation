using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailwayReservation.Api.DTOs.Trains;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Services.Interfaces;

namespace RailwayReservation.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainsController : ControllerBase
    {
        private readonly ITrainService _trainService;

        public TrainsController(ITrainService trainService)
        {
            _trainService = trainService;
        }

        // GET: /api/trains
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Train>>> GetAll()
        {
            var trains = await _trainService.GetAllTrains();
            return Ok(trains);
        }

        // GET: /api/trains/{id}
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<Train>> GetById(int id)
        {
            var train = await _trainService.GetTrainById(id);
            if (train is null) return NotFound();
            return Ok(train);
        }

        // POST: /api/trains
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Train>> Create([FromBody] TrainCreateDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var train = new Train
            {
                TrainName = dto.TrainName,
                Source = dto.Source,
                Destination = dto.Destination,
                AvailableSeats = dto.AvailableSeats
            };

            var created = await _trainService.AddTrain(train);
            return CreatedAtAction(nameof(GetById), new { id = created.TrainId }, created);
        }

        // DELETE: /api/trains/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _trainService.DeleteTrain(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}