using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;

namespace RailwayReservation.Api.Repositories.Implementations
{
    public class PassengerRepository : IPassengerRepository
    {
        private readonly UserManager<Passenger> _userManager;

        public PassengerRepository(UserManager<Passenger> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IEnumerable<Passenger>> GetAllAsync()
        {
            // Identity exposes IQueryable<Passenger> via UserManager.Users
            return await _userManager.Users.AsNoTracking().ToListAsync();
        }

        public async Task<Passenger?> GetByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        /// Creates an Identity user WITHOUT setting a password.
        /// need to set a password, call UserManager.AddPasswordAsync()
        /// AuthController should handle registration with password.
        public async Task<Passenger> AddAsync(Passenger passenger)
        {
            var result = await _userManager.CreateAsync(passenger);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => $"{e.Code}:{e.Description}"));
                throw new InvalidOperationException($"Failed to create passenger: {errors}");
            }
            return passenger;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var passenger = await _userManager.FindByIdAsync(id);
            if (passenger is null) return false;

            var result = await _userManager.DeleteAsync(passenger);
            return result.Succeeded;
        }
    }
}