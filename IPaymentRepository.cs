using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment?> GetByIdAsync(int id);
        Task<IReadOnlyList<Payment>> GetByTicketAsync(int ticketId);

        Task<Payment> AddAsync(Payment entity);
        Task UpdateStatusAsync(int paymentId, string status, string? transactionRef = null);
    }
}