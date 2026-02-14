namespace RailwayReservation.Api.DTOs.Reservations
{
    public class ReservationDto
    {
        public int ReservationId { get; set; }
        public string PassengerId { get; set; } = default!;
        public int TrainId { get; set; }
        public int NumberOfSeats { get; set; }
        public string Status { get; set; } = default!;
        public DateTime ReservationDate { get; set; }
    }
}