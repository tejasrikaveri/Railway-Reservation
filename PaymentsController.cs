using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailwayReservation.Api.DTOs.Payments;
using RailwayReservation.Api.Services.Interfaces;

namespace RailwayReservation.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;
        public PaymentsController(IPaymentService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PaymentCreateDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(ByTicket), new { ticketId = created.TicketId }, created);
        }

        [HttpGet("ticket/{ticketId:int}")]
        public async Task<IActionResult> ByTicket(int ticketId)
        {
            var list = await _service.ListByTicketAsync(ticketId);
            return Ok(list);
        }

        [HttpPost("{paymentId:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> MarkStatus(int paymentId, [FromQuery] string status, [FromQuery] string? txRef = null)
        {
            var ok = await _service.MarkStatusAsync(paymentId, status, txRef);
            return ok ? NoContent() : NotFound();
        }
    }
}