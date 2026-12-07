using CleanTeeth.API.DTOs.DentalOffices;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.DeleteDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.UpdateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeList;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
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

        [HttpGet("GetDentalOfficeById/{id}")]
        public async Task<IActionResult> GetDentalOfficeById(Guid id)
        {
            var query = new GetDentalOfficeDetailQuery { Id = id };

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDentalOffice()
        {
            var query = new GetDentalOfficeListQuery();

            var result = await _mediator.Send(query);
            return Ok(result);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDentalOffice(Guid id, UpdateDentalOfficeDto updateDentalOfficeDto)
        {
            var command = new UpdateDentalOfficeCommand
            {
                Id = id,
                Name = updateDentalOfficeDto.Name
            };

            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDentalOffice(Guid id)
        {
            var command = new DeleteDentalOfficeCommand { Id = id };

            await _mediator.Send(command);
            return NoContent();
        }
    }
}
