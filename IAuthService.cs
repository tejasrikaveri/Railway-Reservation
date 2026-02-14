using RailwayReservation.Api.DTOs.Auth;
using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> GenerateJwtToken(Passenger user);
        Task<Passenger> RegisterAsync(RegisterRequest request);
        Task<string> LoginAsync(LoginRequest request);
    }
}