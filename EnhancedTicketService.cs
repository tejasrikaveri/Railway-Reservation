using RailwayReservation.Api.Models;
using RailwayReservation.Api.Services.Interfaces;

public class EnhancedTicketService
{
    private readonly ITicketService _ticketService;
    private readonly ISeatManagementService _seatService;

    public EnhancedTicketService(
        ITicketService ticketService,
        ISeatManagementService seatService)
    {
        _ticketService = ticketService;
        _seatService = seatService;
    }

    public async Task<Ticket> BookTicketAsync(Ticket ticket)
    {
        // Step 1: Try reserve seat centrally
        var seatReserved = await _seatService
            .TryReserveSeatsAsync(ticket.TrainId, ticket.JourneyDate, 1);

        if (!seatReserved)
            throw new InvalidOperationException("No seats available.");

        try
        {
            // Step 2: Book ticket
            return await _ticketService.BookTicket(ticket);
        }
        catch
        {
            // Step 3: If booking fails → release seat
            await _seatService.ReleaseSeatsAsync(
                ticket.TrainId,
                ticket.JourneyDate,
                1);

            throw;
        }
    }

    public async Task<bool> CancelTicketAsync(int ticketId)
    {
        var ticket = await _ticketService.GetTicketById(ticketId);
        if (ticket == null) return false;

        var result = await _ticketService.CancelTicket(ticketId);

        if (result)
        {
            await _seatService.ReleaseSeatsAsync(
                ticket.TrainId,
                ticket.JourneyDate,
                1);
        }

        return result;
    }
}
