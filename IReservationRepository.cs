using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Repositories.Interfaces
{
    public interface IReservationRepository
    {
        Task<Reservation?> GetByIdAsync(int id);
        Task<IReadOnlyList<Reservation>> GetByPassengerAsync(string passengerId);
        Task<IReadOnlyList<Reservation>> GetByTrainAsync(int trainId, DateTime? from = null, DateTime? to = null);

        Task<Reservation> AddAsync(Reservation entity);
        Task UpdateAsync(Reservation entity);
        Task DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);
    }
}