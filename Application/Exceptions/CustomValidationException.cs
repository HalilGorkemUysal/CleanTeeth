using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Exceptions
{
    public class CustomValidationException : Exception
    {
        public List<string> ValidationErros { get; set; } = [];

        public CustomValidationException(ValidationResult validationResult)
        {
            foreach (var error in validationResult.Errors)
            {
                ValidationErros.Add(error.ErrorMessage);
            }
        }
    }
}
