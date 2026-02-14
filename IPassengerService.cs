using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Services.Interfaces
{
    public interface IPassengerService
    {
        Task<IEnumerable<Passenger>> GetAllAsync();
        Task<Passenger?> GetByIdAsync(string id);
        Task<Passenger> AddAsync(Passenger passenger);
        Task<bool> DeleteAsync(string id);
    }
}