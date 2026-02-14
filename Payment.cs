using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayReservation.Api.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int TicketId { get; set; }              

        [Range(0, 100000)]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Method { get; set; } = "UPI";   

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Success";  

        [MaxLength(200)]
        public string? TransactionReference { get; set; }

        public DateTime PaidAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey(nameof(TicketId))]
        public Ticket Ticket { get; set; } = default!;
    }
}