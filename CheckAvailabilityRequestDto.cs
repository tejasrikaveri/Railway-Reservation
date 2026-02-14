namespace RailwayReservation.Api.DTOs.Availability
{
    public class CheckAvailabilityRequestDto
    {
        public int TrainId { get; set; }
        public DateTime JourneyDate { get; set; }
    }
}