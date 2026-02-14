using Microsoft.Extensions.Logging;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Services.Interfaces;

namespace RailwayReservation.Api.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IPassengerRepository _passengerRepository;
        private readonly ITrainRepository _trainRepository;
        private readonly ILogger<TicketService> _logger;

        public TicketService(
            ITicketRepository ticketRepository,
            IPassengerRepository passengerRepository,
            ITrainRepository trainRepository,
            ILogger<TicketService> logger)
        {
            _ticketRepository = ticketRepository;
            _passengerRepository = passengerRepository;
            _trainRepository = trainRepository;
            _logger = logger;
        }

        public Task<IEnumerable<Ticket>> GetAllTickets()
            => _ticketRepository.GetAllAsync();

        public Task<Ticket?> GetTicketById(int id)
            => _ticketRepository.GetByIdAsync(id);

        public async Task<Ticket> BookTicket(Ticket ticket)
        {
            //Validate passenger exists
            var passenger = await _passengerRepository.GetByIdAsync(ticket.PassengerId);
            if (passenger is null)
                throw new ArgumentException("Passenger not found");

            //Validate train exists
            var train = await _trainRepository.GetByIdAsync(ticket.TrainId);
            if (train is null)
                throw new ArgumentException("Train not found");

            // Seat logic is now handled by SeatManagementService.
            ticket.Status ??= "Booked";

            if (ticket.JourneyDate == default)
                ticket.JourneyDate = DateTime.UtcNow;

            var created = await _ticketRepository.AddAsync(ticket);

            _logger.LogInformation(
                "Ticket booked: {TicketId} for Passenger {PassengerId} on Train {TrainId}",
                created.TicketId,
                created.PassengerId,
                created.TrainId);

            return created;
        }

        public async Task<bool> CancelTicket(int id)
        {
            var ok = await _ticketRepository.CancelAsync(id);

            if (ok)
                _logger.LogInformation("Ticket cancelled: {TicketId}", id);
            else
                _logger.LogWarning("Ticket cancel failed; not found: {TicketId}", id);

            return ok;
        }
    }
}
