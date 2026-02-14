using FluentValidation;
using RailwayReservation.Api.DTOs.Trains;

namespace RailwayReservation.Api.Validators.Trains
{
    public class TrainValidator : AbstractValidator<TrainCreateDto>
    {
        public TrainValidator()
        {
            RuleFor(x => x.TrainName).NotEmpty();
            RuleFor(x => x.Source).NotEmpty();
            RuleFor(x => x.Destination).NotEmpty();
            RuleFor(x => x.AvailableSeats).GreaterThanOrEqualTo(0);
        }
    }
}