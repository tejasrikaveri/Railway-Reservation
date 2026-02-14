using FluentValidation;
using RailwayReservation.Api.DTOs.Auth;

namespace RailwayReservation.Api.Validators.Auth
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().EmailAddress();

            RuleFor(x => x.UserName)
                .NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty();

            RuleFor(x => x.Age)
                .InclusiveBetween(1, 110);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6)
                .Matches("[a-z]").WithMessage("Must contain a lowercase letter.")
                .Matches("[0-9]").WithMessage("Must contain a digit.");
        }
    }
}
