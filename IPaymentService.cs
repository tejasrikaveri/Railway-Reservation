using RailwayReservation.Api.DTOs.Payments;

namespace RailwayReservation.Api.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentDto> CreateAsync(PaymentCreateDto dto);
        Task<IReadOnlyList<PaymentDto>> ListByTicketAsync(int ticketId);
        Task<bool> MarkStatusAsync(int paymentId, string status, string? transactionRef = null);
    }
}