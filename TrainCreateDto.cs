namespace RailwayReservation.Api.DTOs.Trains
{
    public class TrainCreateDto
    {
        public string TrainName { get; set; } = default!;
        public string Source { get; set; } = default!;
        public string Destination { get; set; } = default!;
        public int AvailableSeats { get; set; }
    }
}