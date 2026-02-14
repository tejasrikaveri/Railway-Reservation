namespace RailwayReservation.Api.DTOs.Payments
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public int TicketId { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } = default!;
        public string Status { get; set; } = default!;
        public string? TransactionReference { get; set; }
        public DateTime PaidAtUtc { get; set; }
    }
}