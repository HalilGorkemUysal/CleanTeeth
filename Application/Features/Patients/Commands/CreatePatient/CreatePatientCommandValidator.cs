using Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Commands.CreatePatient
{
    public class CreatePatientCommandValidator : AbstractValidator<CreatePatientCommand>
    {
        public CreatePatientCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("The field {PropertyName} is required")
                                .MaximumLength(250).WithMessage("The field {PropertyName} must not exceed {MaxLength} characters");

            RuleFor(x => x.Email)
                        .NotEmpty().WithMessage("The field {PropertyName} is required")
                        .MaximumLength(254).WithMessage("The field {PropertyName} must not exceed {MaxLength} characters")
                        .EmailAddress().WithMessage("Invalid email format");
        }
    }
}
