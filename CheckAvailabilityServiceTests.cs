using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Api.Services.Implementations;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Data;
using System;
using System.Threading.Tasks;

namespace RailwayReservation.Tests
{
    public class CheckAvailabilityServiceTests
    {
        private readonly Mock<ICheckAvailabilityRepository> _mockRepo;
        private readonly RailwayDbContext _dbContext;
        private readonly CheckAvailabilityService _service;

        public CheckAvailabilityServiceTests()
        {
            _mockRepo = new Mock<ICheckAvailabilityRepository>();

            var options = new DbContextOptionsBuilder<RailwayDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            _dbContext = new RailwayDbContext(options);

            _service = new CheckAvailabilityService(_mockRepo.Object, _dbContext);
        }

        [Fact]
        public async Task GetAvailableSeatsAsync_ShouldReturnSeats_WhenRecordExists()
        {
            // Arrange
            int trainId = 1;
            DateTime journeyDate = DateTime.Today;

            _mockRepo.Setup(r => r.GetAsync(trainId, journeyDate))
                     .ReturnsAsync(new CheckAvailability
                     {
                         TrainId = trainId,
                         JourneyDate = journeyDate,
                         AvailableSeats = 50
                     });

            // Act
            var result = await _service.GetAvailableSeatsAsync(trainId, journeyDate);

            // Assert
            result.Should().Be(50);
        }
    }
}
