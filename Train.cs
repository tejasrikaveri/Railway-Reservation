using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Api.Models
{
    public class Train
    {
        [Key]
        public int TrainId { get; set; }

        [Required, MaxLength(100)]
        public string TrainName { get; set; } = default!;

        [Required]
        public string Source { get; set; } = default!;

        [Required]
        public string Destination { get; set; } = default!;

        [Range(0, 1000)]
        public int AvailableSeats { get; set; }
    }
}