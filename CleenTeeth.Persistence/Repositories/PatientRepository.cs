using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Features.Patients.Queries.GetPatientList;
using CleenTeeth.Persistence.Utilities;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleenTeeth.Persistence.Repositories
{
    public class PatientRepository : Repository<Patient>, IPatientRepository
    {
        private readonly CleanTeethDbContext _context;
        public PatientRepository(CleanTeethDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetFiltered(PatientsFilterDTO filter)
        {
            return await _context.Patients.OrderBy(x => x.Name).Paginate(filter.Page, filter.RecordsPerPage).ToListAsync();
        }
    }
}
