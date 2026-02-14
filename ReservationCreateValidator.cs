using FluentValidation;
using RailwayReservation.Api.DTOs.Reservations;

namespace RailwayReservation.Api.Validators.Reservations
{
    public class ReservationCreateValidator : AbstractValidator<ReservationCreateDto>
    {
        public ReservationCreateValidator()
        {
            RuleFor(x => x.TrainId)
                .GreaterThan(0)
                .WithMessage("TrainId must be greater than 0.");

            RuleFor(x => x.NumberOfSeats)
                .InclusiveBetween(1, 10)
                .WithMessage("Number of Seats must be between 1 and 10.");
        }
    }
}