namespace RailwayReservation.Api.DTOs.Payments
{
    public class PaymentCreateDto
    {
        public int TicketId { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } = default!;
        public string? TransactionReference { get; set; }
    }
}