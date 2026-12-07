using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.DentalOffices.Commands.DeleteDentalOffice
{
    public class DeleteDentalOfficeCommandValidator : AbstractValidator<DeleteDentalOfficeCommand>
    {
        public DeleteDentalOfficeCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("The field {PropertyName} is required");
        }
    }
}
