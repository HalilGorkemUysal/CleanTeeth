using CleanTeeth.Application.Contracts.Repositories;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice
{
    public class CreateDentalOfficeCommandHandler
    {
        private readonly IDentalOfficeRepository _repository;

        public CreateDentalOfficeCommandHandler(IDentalOfficeRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateDentalOfficeCommand command)
        {
            var dentalOffice = new DentalOffice(command.Name);
            var result = await _repository.Add(dentalOffice);

            return result.Id;
        }
    }
}
