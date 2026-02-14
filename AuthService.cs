using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RailwayReservation.Api.DTOs.Auth;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RailwayReservation.Api.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<Passenger> _userManager;
        private readonly IConfiguration _config;

        public AuthService(
            UserManager<Passenger> userManager,
            IConfiguration config)
        {
            _userManager = userManager;
            _config = config;
        }

        public async Task<Passenger> RegisterAsync(RegisterRequest request)
        {
            var user = new Passenger
            {
                Email = request.Email,
                UserName = request.UserName,
                Name = request.Name,
                Age = request.Age,
                Gender = request.Gender,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

            // default assign USER role
            await _userManager.AddToRoleAsync(user, "User");

            return user;
        }

        public async Task<string> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email)
                       ?? throw new Exception("Invalid credentials");

            if (!await _userManager.CheckPasswordAsync(user, request.Password))
                throw new Exception("Invalid credentials");

            return await GenerateJwtToken(user);
        }

        public async Task<string> GenerateJwtToken(Passenger user)
        {
            var jwtSettings = _config.GetSection("Jwt");

            var userRoles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim(ClaimTypes.NameIdentifier, user.Id)
            };

            claims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}