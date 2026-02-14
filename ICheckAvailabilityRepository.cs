using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Repositories.Interfaces
{
    public interface ICheckAvailabilityRepository
    {
        Task<CheckAvailability?> GetAsync(int trainId, DateTime journeyDate);

        Task<CheckAvailability> UpsertAsync(CheckAvailability entity);

        Task<IReadOnlyList<CheckAvailability>> GetTrailAsync(int trainId, int lastN = 10);
    }
}
