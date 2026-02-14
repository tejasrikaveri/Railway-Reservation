using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Api.Models;

namespace RailwayReservation.Api.Data
{
    public class RailwayDbContext : IdentityDbContext<Passenger>
    {
        public RailwayDbContext(DbContextOptions<RailwayDbContext> options)
            : base(options)
        {
        }

        // Existing sets
        public DbSet<Passenger> Passengers => Set<Passenger>();
        public DbSet<Train> Trains => Set<Train>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        // NEW sets (added tables)
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<CheckAvailability> CheckAvailabilities => Set<CheckAvailability>();
        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Existing mappings

            // Ticket -> Passenger (FK: string PassengerId -> Passenger.Id)
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Passenger)
                .WithMany() 
                .HasForeignKey(t => t.PassengerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket -> Train (FK: int TrainId -> Train.TrainId)
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Train)
                .WithMany()
                .HasForeignKey(t => t.TrainId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Constraints from your original file
            modelBuilder.Entity<Train>()
                .Property(t => t.TrainName)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<Passenger>()
                .Property(p => p.Name)
                .HasMaxLength(100)
                .IsRequired(false);

            // NEW mappings for added tables (minimal)

            // Reservation -> Passenger, Train
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Passenger)
                .WithMany()
                .HasForeignKey(r => r.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Train)
                .WithMany()
                .HasForeignKey(r => r.TrainId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .Property(r => r.Status)
                .HasMaxLength(20)
                .IsRequired();

            // CheckAvailability -> Train
            modelBuilder.Entity<CheckAvailability>()
                .HasOne(ca => ca.Train)
                .WithMany()
                .HasForeignKey(ca => ca.TrainId)
                .OnDelete(DeleteBehavior.Cascade);

            // Helpful index to query by train/date
            modelBuilder.Entity<CheckAvailability>()
                .HasIndex(ca => new { ca.TrainId, ca.JourneyDate });

            // Payment -> Ticket
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Ticket)
                .WithMany()
                .HasForeignKey(p => p.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Method)
                .HasMaxLength(20)
                .IsRequired();

            modelBuilder.Entity<Payment>()
                .Property(p => p.Status)
                .HasMaxLength(20)
                .IsRequired();

            modelBuilder.Entity<Payment>()
                .Property(p => p.TransactionReference)
                .HasMaxLength(200);
        }
    }
}
