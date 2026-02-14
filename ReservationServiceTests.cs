using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Xunit;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.DTOs.Reservations;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Services.Interfaces;
using RailwayReservation.Api.Services.Implementations;

namespace RailwayReservation.Tests
{
    public class ReservationServiceTests
    {
        private readonly Mock<IReservationRepository> _repoMock;
        private readonly Mock<ISeatManagementService> _seatServiceMock;

        private readonly ReservationService _service;

        public ReservationServiceTests()
        {
            _repoMock = new Mock<IReservationRepository>();
            _seatServiceMock = new Mock<ISeatManagementService>();

            _service = new ReservationService(
                _repoMock.Object,
                _seatServiceMock.Object
            );
        }

        // 1. Invalid seat count
        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenSeatCountInvalid()
        {
            var dto = new ReservationCreateDto
            {
                TrainId = 1,
                NumberOfSeats = 0
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateAsync("user1", dto));
        }

        // 2. Not enough seats
        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenSeatsUnavailable()
        {
            var dto = new ReservationCreateDto
            {
                TrainId = 1,
                NumberOfSeats = 2
            };

            _seatServiceMock.Setup(x =>
                x.TryReserveSeatsAsync(1, It.IsAny<DateTime>(), 2))
                .ReturnsAsync(false);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateAsync("user1", dto));
        }

        // 3. Successful reservation
        [Fact]
        public async Task CreateAsync_ShouldCreateReservation_WhenValid()
        {
            var dto = new ReservationCreateDto
            {
                TrainId = 1,
                NumberOfSeats = 2
            };

            _seatServiceMock.Setup(x =>
                x.TryReserveSeatsAsync(1, It.IsAny<DateTime>(), 2))
                .ReturnsAsync(true);

            _repoMock.Setup(x => x.AddAsync(It.IsAny<Reservation>()))
                .ReturnsAsync(new Reservation
                {
                    ReservationId = 100,
                    PassengerId = "user1",
                    TrainId = 1,
                    NumberOfSeats = 2,
                    Status = "Pending",
                    ReservationDate = DateTime.UtcNow
                });

            var result = await _service.CreateAsync("user1", dto);

            Assert.NotNull(result);
            Assert.Equal(100, result.ReservationId);
            Assert.Equal("user1", result.PassengerId);
        }

        // 4. Cancel - not found
        [Fact]
        public async Task CancelAsync_ShouldReturnFalse_WhenNotFound()
        {
            _repoMock.Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((Reservation?)null);

            var result = await _service.CancelAsync(1, "user1");

            Assert.False(result);
        }

        // 5. Cancel - success
        [Fact]
        public async Task CancelAsync_ShouldCancelAndReleaseSeats()
        {
            var reservation = new Reservation
            {
                ReservationId = 1,
                PassengerId = "user1",
                TrainId = 1,
                NumberOfSeats = 2,
                Status = "Pending"
            };

            _repoMock.Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(reservation);

            _repoMock.Setup(x => x.UpdateAsync(reservation))
                .Returns(Task.CompletedTask);

            _seatServiceMock.Setup(x =>
                x.ReleaseSeatsAsync(1, It.IsAny<DateTime>(), 2))
                .Returns(Task.CompletedTask);

            var result = await _service.CancelAsync(1, "user1");

            Assert.True(result);
            Assert.Equal("Cancelled", reservation.Status);
        }
    }
}
