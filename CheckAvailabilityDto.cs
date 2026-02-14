namespace RailwayReservation.Api.DTOs.Availability
{
    public class CheckAvailabilityDto
    {
        public int TrainId { get; set; }
        public DateTime JourneyDate { get; set; }
        public int AvailableSeats { get; set; }
    }
}