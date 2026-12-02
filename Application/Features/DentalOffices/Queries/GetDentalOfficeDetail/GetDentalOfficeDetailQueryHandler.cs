using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail
{
    public class GetDentalOfficeDetailQueryHandler : IRequestHandler<GetDentalOfficeDetailQuery, DentalOfficeDetailDTO>
    {
        private readonly IDentalOfficeRepository _repository;
        public GetDentalOfficeDetailQueryHandler(IDentalOfficeRepository repository)
        {
            _repository = repository;
        }
        public async Task<DentalOfficeDetailDTO> Handle(GetDentalOfficeDetailQuery request, CancellationToken cancellationToken)
        {
            var dentalOffice = await _repository.GetById(request.Id);

            if (dentalOffice is null)
            {
                throw new NotFoundException();
            }

            return dentalOffice.ToDTO();
        }
    }
}
