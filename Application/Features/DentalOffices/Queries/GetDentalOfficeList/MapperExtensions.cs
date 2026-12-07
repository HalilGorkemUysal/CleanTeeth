using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeList
{
    public static class MapperExtensions
    {
        public static GetDentalOfficeListDTO ToDto(this DentalOffice dentalOffice)
        {
            return new GetDentalOfficeListDTO
            {
                Id = dentalOffice.Id,
                Name = dentalOffice.Name,
            };
        }
    }
}
