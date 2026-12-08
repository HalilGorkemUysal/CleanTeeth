using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Utilities.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientList
{
    public class GetPatientListQueryHandler : IRequestHandler<GetPatientListQuery, PaginatedDTO<PatientListDTO>>
    {
        private readonly IPatientRepository _repository;

        public GetPatientListQueryHandler(IPatientRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaginatedDTO<PatientListDTO>> Handle(GetPatientListQuery request, CancellationToken cancellationToken)
        {
            var patients = await _repository.GetFiltered(request);
            var totalAmountOfRecords = await _repository.GetTotalAmountOfRecords();
            var patientsDTO = patients.Select(x => MapperExtensions.MapToDto(x)).ToList();

            var paginatedDto = new PaginatedDTO<PatientListDTO>
            {
                Elements = patientsDTO,
                TotalAmountOfRecords = totalAmountOfRecords,
            };

            return paginatedDto;
        }
    }
}
