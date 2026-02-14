using Microsoft.EntityFrameworkCore;
using RailwayReservation.Api.Data;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;

namespace RailwayReservation.Api.Repositories.Implementations
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly RailwayDbContext _db;
        public ReservationRepository(RailwayDbContext db) => _db = db;

        public Task<Reservation?> GetByIdAsync(int id) =>
            _db.Reservations
               .Include(r => r.Train)
               .Include(r => r.Passenger)
               .FirstOrDefaultAsync(r => r.ReservationId == id);

        public async Task<IReadOnlyList<Reservation>> GetByPassengerAsync(string passengerId) =>
            await _db.Reservations
                     .Where(r => r.PassengerId == passengerId)
                     .OrderByDescending(r => r.ReservationDate)
                     .ToListAsync();

        public async Task<IReadOnlyList<Reservation>> GetByTrainAsync(int trainId, DateTime? from = null, DateTime? to = null)
        {
            var q = _db.Reservations.Where(r => r.TrainId == trainId);
            if (from.HasValue) q = q.Where(r => r.ReservationDate >= from.Value);
            if (to.HasValue)   q = q.Where(r => r.ReservationDate <= to.Value);
            return await q.OrderByDescending(r => r.ReservationDate).ToListAsync();
        }

        public async Task<Reservation> AddAsync(Reservation entity)
        {
            _db.Reservations.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(Reservation entity)
        {
            _db.Reservations.Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Reservations.FindAsync(id);
            if (entity is null) return;
            _db.Reservations.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public Task<bool> ExistsAsync(int id) =>
            _db.Reservations.AnyAsync(r => r.ReservationId == id);
    }
}