using CleanTeeth.API.DTOs.DentalOffices;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanTeeth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DentalOfficesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DentalOfficesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDentalOffice(CreateDentalOfficeDto createDentalOfficeDto)
        {
            var command = new CreateDentalOfficeCommand() { Name = createDentalOfficeDto.Name };
            await _mediator.Send(command);
            return Ok();
        }
    }
}
