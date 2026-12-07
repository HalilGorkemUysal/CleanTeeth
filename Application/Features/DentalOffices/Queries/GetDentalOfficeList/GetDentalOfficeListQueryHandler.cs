using CleanTeeth.Application.Contracts.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeList
{
    public class GetDentalOfficeListQueryHandler : IRequestHandler<GetDentalOfficeListQuery, List<GetDentalOfficeListDTO>>
    {
        private readonly IDentalOfficeRepository _repository;
        public GetDentalOfficeListQueryHandler(IDentalOfficeRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetDentalOfficeListDTO>> Handle(GetDentalOfficeListQuery request, CancellationToken cancellationToken)
        {
            var dentalOffices = await _repository.GetAll();

            return dentalOffices.Select(x => x.ToDto()).ToList();
        }
    }
}
