using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailwayReservation.Api.DTOs.Tickets;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Services.Interfaces;
using System.Security.Claims;

namespace RailwayReservation.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        private readonly EnhancedTicketService _enhancedService;

        public TicketsController(
            ITicketService ticketService,
            EnhancedTicketService enhancedService)
        {
            _ticketService = ticketService;
            _enhancedService = enhancedService;
        }

        // GET: /api/tickets
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Ticket>>> GetAll()
        {
            var tickets = await _ticketService.GetAllTickets();
            return Ok(tickets);
        }

        // GET: /api/tickets/{id}
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<Ticket>> GetById(int id)
        {
            var ticket = await _ticketService.GetTicketById(id);
            if (ticket is null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && ticket.PassengerId != currentUserId)
                return Forbid();

            return Ok(ticket);
        }

        // POST: /api/tickets/book
        [HttpPost("book")]
        [Authorize]
        public async Task<ActionResult<Ticket>> Book([FromBody] TicketCreateDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(currentUserId))
                return Unauthorized();

            var ticket = new Ticket
            {
                PassengerId = currentUserId,
                TrainId = dto.TrainId,
                JourneyDate = dto.JourneyDate,
                Status = "Booked"
            };

            var created = await _enhancedService.BookTicketAsync(ticket);

            return CreatedAtAction(nameof(GetById), new { id = created.TicketId }, created);
        }

        // POST: /api/tickets/{id}/cancel
        [HttpPost("{id:int}/cancel")]
        [Authorize]
        public async Task<IActionResult> Cancel(int id)
        {
            var ok = await _enhancedService.CancelTicketAsync(id);
            if (!ok) return NotFound();

            return NoContent();
        }
    }
}
