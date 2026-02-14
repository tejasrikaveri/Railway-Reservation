using RailwayReservation.Api.DTOs.Reservations;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Services.Interfaces;

namespace RailwayReservation.Api.Services.Implementations
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _repo;
        private readonly ISeatManagementService _seatService;

        public ReservationService(
            IReservationRepository repo,
            ISeatManagementService seatService)
        {
            _repo = repo;
            _seatService = seatService;
        }

        public async Task<ReservationDto?> GetAsync(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r is null) return null;

            return new ReservationDto
            {
                ReservationId = r.ReservationId,
                PassengerId = r.PassengerId,
                TrainId = r.TrainId,
                NumberOfSeats = r.NumberOfSeats,
                Status = r.Status,
                ReservationDate = r.ReservationDate
            };
        }

        public async Task<IReadOnlyList<ReservationDto>> GetByPassengerAsync(string passengerId)
        {
            var list = await _repo.GetByPassengerAsync(passengerId);

            return list.Select(r => new ReservationDto
            {
                ReservationId = r.ReservationId,
                PassengerId = r.PassengerId,
                TrainId = r.TrainId,
                NumberOfSeats = r.NumberOfSeats,
                Status = r.Status,
                ReservationDate = r.ReservationDate
            }).ToList();
        }

        public async Task<ReservationDto> CreateAsync(string passengerId, ReservationCreateDto dto)
        {
            if (dto.NumberOfSeats <= 0)
                throw new ArgumentException("Number of seats must be greater than 0");

            // Centralized seat reservation
            var seatsReserved = await _seatService.TryReserveSeatsAsync(
                dto.TrainId,
                DateTime.UtcNow,
                dto.NumberOfSeats);

            if (!seatsReserved)
                throw new InvalidOperationException("Not enough seats available");

            try
            {
                var entity = new Reservation
                {
                    PassengerId = passengerId,
                    TrainId = dto.TrainId,
                    NumberOfSeats = dto.NumberOfSeats,
                    Status = "Pending",
                    ReservationDate = DateTime.UtcNow
                };

                var saved = await _repo.AddAsync(entity);

                return new ReservationDto
                {
                    ReservationId = saved.ReservationId,
                    PassengerId = saved.PassengerId,
                    TrainId = saved.TrainId,
                    NumberOfSeats = saved.NumberOfSeats,
                    Status = saved.Status,
                    ReservationDate = saved.ReservationDate
                };
            }
            catch
            {
                // If saving fails → release seats
                await _seatService.ReleaseSeatsAsync(
                    dto.TrainId,
                    DateTime.UtcNow,
                    dto.NumberOfSeats);

                throw;
            }
        }

        public async Task<bool> CancelAsync(int id, string passengerId)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r is null || r.PassengerId != passengerId)
                return false;

            if (string.Equals(r.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                return true;

            r.Status = "Cancelled";
            await _repo.UpdateAsync(r);

            //Release seats centrally
            await _seatService.ReleaseSeatsAsync(
                r.TrainId,
                DateTime.UtcNow,
                r.NumberOfSeats);

            return true;
        }
    }
}
