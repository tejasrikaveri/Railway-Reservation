using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayReservation.Api.Models
{
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }

        [Required]
        public string PassengerId { get; set; } = default!;   // FK → AspNetUsers

        [Required]
        public int TrainId { get; set; }                      // FK → Train

        [Range(1, 10)]
        public int NumberOfSeats { get; set; }

        public DateTime ReservationDate { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";  // Pending / Confirmed / Cancelled

        // Navigation Properties
        [ForeignKey(nameof(PassengerId))]
        public Passenger Passenger { get; set; } = default!;

        [ForeignKey(nameof(TrainId))]
        public Train Train { get; set; } = default!;
    }
}