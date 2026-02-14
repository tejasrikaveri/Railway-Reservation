using Microsoft.EntityFrameworkCore;
using RailwayReservation.Api.Data;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Interfaces;

namespace RailwayReservation.Api.Repositories.Implementations
{
    public class TicketRepository : ITicketRepository
    {
        private readonly RailwayDbContext _context;

        public TicketRepository(RailwayDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ticket>> GetAllAsync()
        {
            return await _context.Tickets
                .AsNoTracking()
                .Include(t => t.Passenger)
                .Include(t => t.Train)
                .ToListAsync();
        }

        public async Task<Ticket?> GetByIdAsync(int id)
        {
            return await _context.Tickets
                .Include(t => t.Passenger)
                .Include(t => t.Train)
                .FirstOrDefaultAsync(t => t.TicketId == id);
        }

        public async Task<Ticket> AddAsync(Ticket ticket)
        {
            await _context.Tickets.AddAsync(ticket);
            await _context.SaveChangesAsync();
            return ticket;
        }

        public async Task<bool> CancelAsync(int id)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.TicketId == id);

            if (ticket is null) return false;
            if (ticket.Status == "Cancelled") return true;

            ticket.Status = "Cancelled";

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
