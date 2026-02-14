using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Api.Models
{
    public class Ticket
    {
        [Key]
        public int TicketId { get; set; }

        [Required]
        public string PassengerId { get; set; } = default!;
        public Passenger Passenger { get; set; } = default!;

        [Required]
        public int TrainId { get; set; }
        public Train Train { get; set; } = default!;

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Booked";

        public DateTime JourneyDate { get; set; }
    }
}