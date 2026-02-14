using Microsoft.EntityFrameworkCore;
using RailwayReservation.Api.Data;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;

namespace RailwayReservation.Api.Repositories.Implementations
{
    public class CheckAvailabilityRepository : ICheckAvailabilityRepository
    {
        private readonly RailwayDbContext _db;
        public CheckAvailabilityRepository(RailwayDbContext db) => _db = db;

        public Task<CheckAvailability?> GetAsync(int trainId, DateTime journeyDate) =>
            _db.CheckAvailabilities.FirstOrDefaultAsync(x => x.TrainId == trainId && x.JourneyDate == journeyDate);

        public async Task<CheckAvailability> UpsertAsync(CheckAvailability entity)
        {
            var existing = await GetAsync(entity.TrainId, entity.JourneyDate);
            if (existing is null)
            {
                _db.CheckAvailabilities.Add(entity);
            }
            else
            {
                existing.AvailableSeats = entity.AvailableSeats;
                existing.CheckedAtUtc = DateTime.UtcNow;
                _db.CheckAvailabilities.Update(existing);
                entity = existing;
            }
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<IReadOnlyList<CheckAvailability>> GetTrailAsync(int trainId, int lastN = 10) =>
            await _db.CheckAvailabilities
                     .Where(x => x.TrainId == trainId)
                     .OrderByDescending(x => x.CheckedAtUtc)
                     .Take(lastN)
                     .ToListAsync();
    }
}
