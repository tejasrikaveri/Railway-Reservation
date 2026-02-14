using RailwayReservation.Api.DTOs.Availability;

namespace RailwayReservation.Api.Services.Interfaces
{
    public interface ICheckAvailabilityService
    {
        Task<int> GetAvailableSeatsAsync(int trainId, DateTime journeyDate);
        Task<int> UpsertAvailabilityAsync(CheckAvailabilityRequestDto dto, int newAvailableSeats);
    }
}