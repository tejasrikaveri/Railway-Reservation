namespace RailwayReservation.Api.DTOs.Reservations
{
    public class ReservationCreateDto
    {
        public int TrainId { get; set; }
        public int NumberOfSeats { get; set; }
        
    }
}