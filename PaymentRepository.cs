using Microsoft.EntityFrameworkCore;
using RailwayReservation.Api.Data;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;

namespace RailwayReservation.Api.Repositories.Implementations
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly RailwayDbContext _db;
        public PaymentRepository(RailwayDbContext db) => _db = db;

        public Task<Payment?> GetByIdAsync(int id) =>
            _db.Payments
               .Include(p => p.Ticket)
               .FirstOrDefaultAsync(p => p.PaymentId == id);

        public async Task<IReadOnlyList<Payment>> GetByTicketAsync(int ticketId) =>
            await _db.Payments
                     .Where(p => p.TicketId == ticketId)
                     .OrderByDescending(p => p.PaidAtUtc)
                     .ToListAsync();

        public async Task<Payment> AddAsync(Payment entity)
        {
            _db.Payments.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateStatusAsync(int paymentId, string status, string? transactionRef = null)
        {
            var p = await _db.Payments.FirstOrDefaultAsync(x => x.PaymentId == paymentId);
            if (p is null) return;

            p.Status = status;
            if (!string.IsNullOrWhiteSpace(transactionRef))
                p.TransactionReference = transactionRef;

            await _db.SaveChangesAsync();
        }
    }
}