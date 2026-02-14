using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Repositories.Interfaces
{
    public interface ITrainRepository
    {
        Task<IEnumerable<Train>> GetAllAsync();
        Task<Train?> GetByIdAsync(int id);
        Task<Train> AddAsync(Train train);
        Task<Train> UpdateAsync(Train train);
        Task<bool> DeleteAsync(int id);
    }
}