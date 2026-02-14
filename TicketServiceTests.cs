using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Services.Implementations;

namespace RailwayReservation.Tests
{
    public class TicketServiceTests
    {
        private readonly Mock<ITicketRepository> _ticketRepoMock;
        private readonly Mock<IPassengerRepository> _passengerRepoMock;
        private readonly Mock<ITrainRepository> _trainRepoMock;
        private readonly Mock<ILogger<TicketService>> _loggerMock;

        private readonly TicketService _service;

        public TicketServiceTests()
        {
            _ticketRepoMock = new Mock<ITicketRepository>();
            _passengerRepoMock = new Mock<IPassengerRepository>();
            _trainRepoMock = new Mock<ITrainRepository>();
            _loggerMock = new Mock<ILogger<TicketService>>();

            _service = new TicketService(
                _ticketRepoMock.Object,
                _passengerRepoMock.Object,
                _trainRepoMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task BookTicket_ShouldThrow_WhenPassengerNotFound()
        {
            var ticket = new Ticket { PassengerId = "1", TrainId = 1 };

            _passengerRepoMock.Setup(x => x.GetByIdAsync("1"))
                              .ReturnsAsync((Passenger?)null);

            await Assert.ThrowsAsync<ArgumentException>(() => _service.BookTicket(ticket));
        }

        [Fact]
        public async Task BookTicket_ShouldThrow_WhenTrainNotFound()
        {
            var ticket = new Ticket { PassengerId = "1", TrainId = 1 };

            _passengerRepoMock.Setup(x => x.GetByIdAsync("1"))
                              .ReturnsAsync(new Passenger());

            _trainRepoMock.Setup(x => x.GetByIdAsync(1))
                          .ReturnsAsync((Train?)null);

            await Assert.ThrowsAsync<ArgumentException>(() => _service.BookTicket(ticket));
        }

        [Fact]
        public async Task BookTicket_ShouldReturnCreatedTicket_WhenValid()
        {
            var ticket = new Ticket
            {
                TicketId = 10,
                PassengerId = "1",
                TrainId = 1
            };

            _passengerRepoMock.Setup(x => x.GetByIdAsync("1"))
                              .ReturnsAsync(new Passenger());

            _trainRepoMock.Setup(x => x.GetByIdAsync(1))
                          .ReturnsAsync(new Train());

            _ticketRepoMock.Setup(x => x.AddAsync(It.IsAny<Ticket>()))
                           .ReturnsAsync(ticket);

            var result = await _service.BookTicket(ticket);

            Assert.NotNull(result);
            Assert.Equal(10, result.TicketId);
            Assert.Equal("Booked", result.Status);
        }

        [Fact]
        public async Task CancelTicket_ShouldReturnTrue_WhenCancelled()
        {
            _ticketRepoMock.Setup(x => x.CancelAsync(1))
                           .ReturnsAsync(true);

            var result = await _service.CancelTicket(1);

            Assert.True(result);
        }

        [Fact]
        public async Task CancelTicket_ShouldReturnFalse_WhenNotFound()
        {
            _ticketRepoMock.Setup(x => x.CancelAsync(1))
                           .ReturnsAsync(false);

            var result = await _service.CancelTicket(1);

            Assert.False(result);
        }

        [Fact]
        public async Task GetAllTickets_ShouldReturnTicket()
        {
            var tickets = new List<Ticket>
            {
                new Ticket {PassengerId = "1" , TrainId = 1},
                new Ticket {PassengerId = "2" , TrainId = 2}
                
            };
            _ticketRepoMock.Setup(x => x.GetAllAsync()).ReturnsAsync(tickets);
            var result = await _service.GetAllTickets();
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }
    }
}
