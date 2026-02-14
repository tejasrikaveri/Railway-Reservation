using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Services.Interfaces
{
    public interface ITrainService
    {
        Task<IEnumerable<Train>> GetAllTrains();
        Task<Train?> GetTrainById(int id);
        Task<Train> AddTrain(Train train);
        Task<bool> DeleteTrain(int id);
    }
}