using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Tests.Application.Features.DentalOffices.Commands.CreateDentalOffice
{
    [TestClass]
    public class CreateDentalOfficeCommandValidatorTests
    {
        private readonly CreateDentalOfficeCommandValidator _validator = new();


        [TestMethod]
        public void Validate_WithName_IsValid()
        {
            var command = new CreateDentalOfficeCommand() { Name = " "};

            var result = _validator.Validate(command);

            Assert.IsFalse(result.IsValid);
        }
    }
}
