using FluentValidation;
using RailwayReservation.Api.DTOs.Availability;

namespace RailwayReservation.Api.Validators.Availability
{
    public class CheckAvailabilityRequestValidator : AbstractValidator<CheckAvailabilityRequestDto>
    {
        public CheckAvailabilityRequestValidator()
        {
            RuleFor(x => x.TrainId)
                .GreaterThan(0)
                .WithMessage("TrainId must be greater than 0.");

            RuleFor(x => x.JourneyDate)
                .NotEmpty()
                .WithMessage("Journey date is required.");

            RuleFor(x => x.JourneyDate.Date)
                .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
                .WithMessage("Journey date must not be in the past.");
        }
    }
}