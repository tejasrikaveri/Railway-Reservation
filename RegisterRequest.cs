namespace RailwayReservation.Api.DTOs.Auth
{
    public class RegisterRequest
    {
        public string Email { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string Name { get; set; } = default!;
        public int Age { get; set; }
        public string? Gender { get; set; }
        public string Password { get; set; } = default!;
    }
}
