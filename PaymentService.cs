using RailwayReservation.Api.DTOs.Payments;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Services.Interfaces;

namespace RailwayReservation.Api.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly ITicketRepository _ticketRepo;
        private readonly IReservationRepository _reservationRepo;

        public PaymentService(
            IPaymentRepository paymentRepo,
            ITicketRepository ticketRepo,
            IReservationRepository reservationRepo)
        {
            _paymentRepo = paymentRepo;
            _ticketRepo = ticketRepo;
            _reservationRepo = reservationRepo;
        }

        public async Task<PaymentDto> CreateAsync(PaymentCreateDto dto)
        {
            //Validate ticket exists
            var ticket = await _ticketRepo.GetByIdAsync(dto.TicketId);
            if (ticket is null)
                throw new ArgumentException("Ticket not found");

            //Ticket should not be cancelled
            if (ticket.Status == "Cancelled")
                throw new InvalidOperationException("Cannot pay for cancelled ticket");

            var entity = new Payment
            {
                TicketId = dto.TicketId,
                Amount = dto.Amount,
                Method = dto.Method,
                Status = "Success", // assume success
                TransactionReference = dto.TransactionReference,
                PaidAtUtc = DateTime.UtcNow
            };

            var saved = await _paymentRepo.AddAsync(entity);

            //Confirm reservation if exists
            var reservations = await _reservationRepo
                .GetByPassengerAsync(ticket.PassengerId);

            var relatedReservation = reservations
                .FirstOrDefault(r =>
                    r.TrainId == ticket.TrainId &&
                    r.Status == "Pending");

            if (relatedReservation != null)
            {
                relatedReservation.Status = "Confirmed";
                await _reservationRepo.UpdateAsync(relatedReservation);
            }

            return new PaymentDto
            {
                PaymentId = saved.PaymentId,
                TicketId = saved.TicketId,
                Amount = saved.Amount,
                Method = saved.Method,
                Status = saved.Status,
                TransactionReference = saved.TransactionReference,
                PaidAtUtc = saved.PaidAtUtc
            };
        }

        public async Task<IReadOnlyList<PaymentDto>> ListByTicketAsync(int ticketId)
        {
            var list = await _paymentRepo.GetByTicketAsync(ticketId);

            return list.Select(p => new PaymentDto
            {
                PaymentId = p.PaymentId,
                TicketId = p.TicketId,
                Amount = p.Amount,
                Method = p.Method,
                Status = p.Status,
                TransactionReference = p.TransactionReference,
                PaidAtUtc = p.PaidAtUtc
            }).ToList();
        }

        public async Task<bool> MarkStatusAsync(int paymentId, string status, string? transactionRef = null)
        {
            await _paymentRepo.UpdateStatusAsync(paymentId, status, transactionRef);
            return true;
        }
    }
}
