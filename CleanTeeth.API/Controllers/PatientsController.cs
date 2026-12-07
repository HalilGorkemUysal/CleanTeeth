using CleanTeeth.API.DTOs.Patients;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Features.Patients.Commands.CreatePatient;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanTeeth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePatient(CreatePatientDto createPatientDto)
        {
            var command = new CreatePatientCommand
            {
                Email = createPatientDto.Email,
                Name = createPatientDto.Name,
            };

            await _mediator.Send(command);
            
            return Ok();
        }
    }
}
