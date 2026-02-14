using Microsoft.EntityFrameworkCore;
using RailwayReservation.Api.Data;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;

namespace RailwayReservation.Api.Repositories.Implementations
{
    public class TrainRepository : ITrainRepository
    {
        private readonly RailwayDbContext _context;

        public TrainRepository(RailwayDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Train>> GetAllAsync()
            => await _context.Trains.AsNoTracking().ToListAsync();

        public async Task<Train?> GetByIdAsync(int id)
            => await _context.Trains.FindAsync(id);

        public async Task<Train> AddAsync(Train train)
        {
            await _context.Trains.AddAsync(train);
            await _context.SaveChangesAsync();
            return train;
        }

        public async Task<Train> UpdateAsync(Train train)
        {
            _context.Trains.Update(train);
            await _context.SaveChangesAsync();
            return train;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var train = await _context.Trains.FindAsync(id);
            if (train is null) return false;

            _context.Trains.Remove(train);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}