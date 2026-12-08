using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientList
{
    public static class MapperExtensions
    {
        public static PatientListDTO MapToDto(Patient patient)
        {
            var dto = new PatientListDTO()
            {
                Id = patient.Id,
                Email = patient.Email.Value,
                Name = patient.Name,
            };

            return dto;
        }
    }
}
