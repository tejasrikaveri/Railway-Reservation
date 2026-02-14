using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Repositories.Interfaces
{
    public interface ITicketRepository
    {
        Task<IEnumerable<Ticket>> GetAllAsync();
        Task<Ticket?> GetByIdAsync(int id);
        Task<Ticket> AddAsync(Ticket ticket);
        Task<bool> CancelAsync(int id);
    }
}