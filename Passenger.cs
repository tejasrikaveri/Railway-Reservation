using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Api.Models
{
    public class Passenger : IdentityUser
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = default!;

        [Range(1, 110)]
        public int Age { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }
    }
}