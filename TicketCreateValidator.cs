using FluentValidation;
using RailwayReservation.Api.DTOs.Tickets;

namespace RailwayReservation.Api.Validators.Tickets
{
    public class TicketCreateValidator : AbstractValidator<TicketCreateDto>
    {
        public TicketCreateValidator()
        {
            //RuleFor(x => x.PassengerId).NotEmpty();
            RuleFor(x => x.TrainId).GreaterThan(0);
            RuleFor(x => x.JourneyDate).GreaterThan(DateTime.UtcNow.AddDays(-1));
        }
    }
}