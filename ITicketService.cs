using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Services.Interfaces
{
    public interface ITicketService
    {
        Task<IEnumerable<Ticket>> GetAllTickets();
        Task<Ticket?> GetTicketById(int id);
        Task<Ticket> BookTicket(Ticket ticket);
        Task<bool> CancelTicket(int id);
    }
}