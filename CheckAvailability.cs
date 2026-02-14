using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayReservation.Api.Models
{
    public class CheckAvailability
    {
        [Key]
        public int CheckAvailabilityId { get; set; }

        [Required]
        public int TrainId { get; set; }              // FK → Train

        [Required]
        public DateTime JourneyDate { get; set; }

        [Range(0, 5000)]
        public int AvailableSeats { get; set; }

        public DateTime CheckedAtUtc { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(TrainId))]
        public Train Train { get; set; } = default!;
    }
}