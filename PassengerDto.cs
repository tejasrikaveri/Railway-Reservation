namespace RailwayReservation.Api.DTOs.Passengers
{
    public class PassengerDto
    {
        public string Id { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Name { get; set; } = default!;
        public int Age { get; set; }
        public string? Gender { get; set; }
    }
}