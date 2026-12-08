using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientDetail
{
    public class GetPatientDetailQueryHandler : IRequestHandler<GetPatientDetailQuery, PatientDetailDTO>
    {
        private readonly IPatientRepository _repository;

        public GetPatientDetailQueryHandler(IPatientRepository reposittory)
        {
            _repository = reposittory;
        }

        public async Task<PatientDetailDTO> Handle(GetPatientDetailQuery request, CancellationToken cancellationToken)
        {
            var patient = await _repository.GetById(request.Id);

            if(patient is null)
            {
                throw new NotFoundException();
            }

            return patient.ToDto();
        }
    }
}
