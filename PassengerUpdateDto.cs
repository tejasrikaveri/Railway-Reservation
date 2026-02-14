namespace RailwayReservation.Api.DTOs.Passengers
{
    public class PassengerUpdateDto
    {
        public string Name { get; set; } = default!;
        public int Age { get; set; }
        public string? Gender { get; set; }
    }
}