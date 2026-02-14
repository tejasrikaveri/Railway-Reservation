using RailwayReservation.Api.DTOs.Reservations;

namespace RailwayReservation.Api.Services.Interfaces
{
    public interface IReservationService
    {
        Task<ReservationDto?> GetAsync(int id);
        Task<IReadOnlyList<ReservationDto>> GetByPassengerAsync(string passengerId);
        Task<ReservationDto> CreateAsync(string passengerId, ReservationCreateDto dto);
        Task<bool> CancelAsync(int id, string passengerId);
    }
}