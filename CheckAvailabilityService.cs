using RailwayReservation.Api.Data;
using RailwayReservation.Api.DTOs.Availability;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Services.Interfaces;

namespace RailwayReservation.Api.Services.Implementations
{
    public class CheckAvailabilityService : ICheckAvailabilityService
    {
        private readonly ICheckAvailabilityRepository _repo;
        private readonly RailwayDbContext _db;

        public CheckAvailabilityService(
            ICheckAvailabilityRepository repo,
            RailwayDbContext db)
        {
            _repo = repo;
            _db = db;
        }

        // Get available seats
        public async Task<int> GetAvailableSeatsAsync(int trainId, DateTime journeyDate)
        {
            var rec = await _repo.GetAsync(trainId, journeyDate);

            if (rec != null)
                return rec.AvailableSeats;

            //Fallback to Train table if snapshot does not exist
            var train = await _db.Trains.FindAsync(trainId);
            return train?.AvailableSeats ?? 0;
        }

        // 🔹 Insert or Update availability
        public async Task<int> UpsertAvailabilityAsync(
            CheckAvailabilityRequestDto dto,
            int newAvailableSeats)
        {
            var entity = new CheckAvailability
            {
                TrainId = dto.TrainId,
                JourneyDate = dto.JourneyDate,
                AvailableSeats = newAvailableSeats,
                CheckedAtUtc = DateTime.UtcNow
            };

            var saved = await _repo.UpsertAsync(entity);

            // Sync Train table
            var train = await _db.Trains.FindAsync(dto.TrainId);
            if (train != null)
            {
                train.AvailableSeats = newAvailableSeats;
                await _db.SaveChangesAsync();
            }

            return saved.AvailableSeats;
        }
    }
}
