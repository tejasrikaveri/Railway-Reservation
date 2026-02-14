using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Repositories.Interfaces
{
    public interface IPassengerRepository
    {
        Task<IEnumerable<Passenger>> GetAllAsync();
        Task<Passenger?> GetByIdAsync(string id);
        Task<Passenger> AddAsync(Passenger passenger);
        Task<bool> DeleteAsync(string id);
    }
}