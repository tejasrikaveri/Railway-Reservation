using FluentValidation;
using RailwayReservation.Api.DTOs.Payments;

namespace RailwayReservation.Api.Validators.Payments
{
    public class PaymentCreateValidator : AbstractValidator<PaymentCreateDto>
    {
        private static readonly string[] AllowedMethods = 
            { "UPI", "CARD", "NETBANKING", "WALLET", "CASH" };

        public PaymentCreateValidator()
        {
            RuleFor(x => x.TicketId)
                .GreaterThan(0)
                .WithMessage("TicketId must be greater than 0.");

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("Amount must be greater than 0.");

            RuleFor(x => x.Method)
                .NotEmpty()
                .Must(m => AllowedMethods.Contains(m.ToUpperInvariant()))
                .WithMessage($"Method must be one of: {string.Join(", ", AllowedMethods)}");
        }
    }
}