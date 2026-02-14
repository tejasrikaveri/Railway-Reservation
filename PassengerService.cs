using Microsoft.Extensions.Logging;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Services.Interfaces;

namespace RailwayReservation.Api.Services.Implementations
{
    public class PassengerService : IPassengerService
    {
        private readonly IPassengerRepository _passengerRepository;
        private readonly ILogger<PassengerService> _logger;

        public PassengerService(
            IPassengerRepository passengerRepository,
            ILogger<PassengerService> logger)
        {
            _passengerRepository = passengerRepository;
            _logger = logger;
        }

        public Task<IEnumerable<Passenger>> GetAllAsync()
            => _passengerRepository.GetAllAsync();

        public Task<Passenger?> GetByIdAsync(string id)
            => _passengerRepository.GetByIdAsync(id);

        /// Creates a Passenger (without password). Use Auth for registration with password.
    
        public async Task<Passenger> AddAsync(Passenger passenger)
        {
            if (string.IsNullOrWhiteSpace(passenger.Email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(passenger.UserName))
                passenger.UserName = passenger.Email;

            var created = await _passengerRepository.AddAsync(passenger);
            _logger.LogInformation("Passenger created: {PassengerId}", created.Id);
            return created;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var ok = await _passengerRepository.DeleteAsync(id);
            if (ok)
                _logger.LogInformation("Passenger deleted: {PassengerId}", id);
            else
                _logger.LogWarning("Passenger delete failed; not found: {PassengerId}", id);

            return ok;
        }
    }
}