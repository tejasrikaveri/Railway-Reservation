using Microsoft.Extensions.Logging;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Services.Interfaces;

namespace RailwayReservation.Api.Services.Implementations
{
    public class TrainService : ITrainService
    {
        private readonly ITrainRepository _trainRepository;
        private readonly ILogger<TrainService> _logger;

        public TrainService(ITrainRepository trainRepository, ILogger<TrainService> logger)
        {
            _trainRepository = trainRepository;
            _logger = logger;
        }

        public Task<IEnumerable<Train>> GetAllTrains()
            => _trainRepository.GetAllAsync();

        public Task<Train?> GetTrainById(int id)
            => _trainRepository.GetByIdAsync(id);

        public async Task<Train> AddTrain(Train train)
        {
            if (string.IsNullOrWhiteSpace(train.TrainName))
                throw new ArgumentException("TrainName is required.");
            if (string.IsNullOrWhiteSpace(train.Source))
                throw new ArgumentException("Source is required.");
            if (string.IsNullOrWhiteSpace(train.Destination))
                throw new ArgumentException("Destination is required.");
            if (train.AvailableSeats < 0)
                throw new ArgumentException("AvailableSeats cannot be negative.");

            var created = await _trainRepository.AddAsync(train);
            _logger.LogInformation("Train created: {TrainId}", created.TrainId);
            return created;
        }

        public async Task<bool> DeleteTrain(int id)
        {
            var ok = await _trainRepository.DeleteAsync(id);
            if (ok)
                _logger.LogInformation("Train deleted: {TrainId}", id);
            else
                _logger.LogWarning("Train delete failed; not found: {TrainId}", id);

            return ok;
        }
    }
}