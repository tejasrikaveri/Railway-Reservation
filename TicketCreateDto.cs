namespace RailwayReservation.Api.DTOs.Tickets
{
    public class TicketCreateDto
    {
        public int TrainId { get; set; }
        public DateTime JourneyDate { get; set; }
    }
}