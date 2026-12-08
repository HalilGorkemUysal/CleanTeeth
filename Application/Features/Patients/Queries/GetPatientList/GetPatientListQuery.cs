using CleanTeeth.Application.Utilities.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientList
{
    public class GetPatientListQuery : PatientsFilterDTO, IRequest<PaginatedDTO<PatientListDTO>>
    {
    }
}
