using FluentValidation;
using RailwayReservation.Api.DTOs.Passengers;

namespace RailwayReservation.Api.Validators.Passengers
{
    public class PassengerUpdateValidator : AbstractValidator<PassengerUpdateDto>
    {
        public PassengerUpdateValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Age).InclusiveBetween(1, 110);
        }
    }
}