using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RailwayReservation.Api.Data;
using RailwayReservation.Api.Models;
using RailwayReservation.Api.Repositories.Implementations;
using RailwayReservation.Api.Repositories.Interfaces;
using RailwayReservation.Api.Services.Implementations;
using RailwayReservation.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// 1) Database (SQL Server)
builder.Services.AddDbContext<RailwayDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2) Identity + Roles
builder.Services
    .AddIdentityCore<Passenger>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<RailwayDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// 3) JWT Authentication
var jwtSection = builder.Configuration.GetSection("Jwt");
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // enable HTTPS in production
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        IssuerSigningKey = signingKey,
        ClockSkew = TimeSpan.FromSeconds(30)
    };
});

// 4) Authorization
builder.Services.AddAuthorization();

// 5) Controllers + FluentValidation
builder.Services.AddControllers();

// FluentValidation (requires package FluentValidation.AspNetCore)
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RailwayReservation.Api.Validators.Auth.RegisterRequestValidator>();

// 6) CORS
const string CorsPolicy = "AllowLocalDev";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .SetIsOriginAllowed(_ => true);
    });
});

// 7) Swagger + Bearer Auth
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc(
        builder.Configuration["Swagger:Version"] ?? "v1",
        new OpenApiInfo
        {
            Title = builder.Configuration["Swagger:Title"] ?? "RailwayReservation API",
            Version = builder.Configuration["Swagger:Version"] ?? "v1",
            Description = builder.Configuration["Swagger:Description"] ?? "RailwayReservation Web API"
        });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter: **Bearer {your JWT token}**",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    c.AddSecurityDefinition("Bearer", securityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    });
});

// 8) Dependency Injection (Repos & Services)
// Existing
builder.Services.AddScoped<IPassengerRepository, PassengerRepository>();
builder.Services.AddScoped<ITrainRepository, TrainRepository>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();

builder.Services.AddScoped<IPassengerService, PassengerService>();
builder.Services.AddScoped<ITrainService, TrainService>();
builder.Services.AddScoped<ITicketService, TicketService>();

// NEW: Repositories for Reservation, CheckAvailability, Payment
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<ICheckAvailabilityRepository, CheckAvailabilityRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// NEW: Services for Reservation, CheckAvailability, Payment
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<ICheckAvailabilityService, CheckAvailabilityService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<ISeatManagementService, SeatManagementService>();
builder.Services.AddScoped<EnhancedTicketService>();


// Auth/JWT service
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// 9) HTTP Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(CorsPolicy);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 10) Identity Seeding
await app.UseIdentitySeederAsync();

app.Run();