using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeList
{
    public class GetDentalOfficeListQuery : IRequest<List<GetDentalOfficeListDTO>>
    {
    }
}
