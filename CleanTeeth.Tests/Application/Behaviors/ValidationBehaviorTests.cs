using CleanTeeth.Application.Behaviors;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using FluentValidation;
using MediatR;
using NSubstitute;

namespace CleanTeeth.Tests.Application.Behaviors
{
    [TestClass]
    public class ValidationBehaviorTests
    {
        private readonly ValidationBehavior<CreateDentalOfficeCommand, Guid> _validationBehavior;
        private readonly CreateDentalOfficeCommandValidator _validator = new();
        private readonly RequestHandlerDelegate<Guid> _next;
        private readonly Guid _expectedId = Guid.NewGuid();

        public ValidationBehaviorTests()
        {
            _validationBehavior = new ValidationBehavior<CreateDentalOfficeCommand, Guid>(
                new IValidator<CreateDentalOfficeCommand>[] { _validator });

            _next = Substitute.For<RequestHandlerDelegate<Guid>>();
            _next().Returns(_expectedId);
        }

        [TestMethod]
        public async Task Handle_ValidCommand_CallsNextAndReturnsResult()
        {
            var command = new CreateDentalOfficeCommand { Name = "Dental Office A" };

            var result = await _validationBehavior.Handle(command, _next, CancellationToken.None);

            Assert.AreEqual(_expectedId, result);
            await _next.Received(1)();
        }

        [TestMethod]
        public async Task Handle_InvalidCommand_ThrowsCustomValidationException()
        {
            var command = new CreateDentalOfficeCommand { Name = "" };

            await Assert.ThrowsExactlyAsync<CustomValidationException>(
                () => _validationBehavior.Handle(command, _next, CancellationToken.None));
        }

        [TestMethod]
        public async Task Handle_InvalidCommand_DoesNotCallNext()
        {
            var command = new CreateDentalOfficeCommand { Name = "" };

            try
            {
                await _validationBehavior.Handle(command, _next, CancellationToken.None);
            }
            catch (CustomValidationException)
            {
                // beklenen durum
            }

            await _next.DidNotReceive()();
        }

        [TestMethod]
        public async Task Handle_NoValidators_CallsNext()
        {
            var behavior = new ValidationBehavior<CreateDentalOfficeCommand, Guid>(
                Enumerable.Empty<IValidator<CreateDentalOfficeCommand>>());
            var command = new CreateDentalOfficeCommand { Name = "" };

            var result = await behavior.Handle(command, _next, CancellationToken.None);

            Assert.AreEqual(_expectedId, result);
            await _next.Received(1)();
        }
    }
}