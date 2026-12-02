using CleanTeeth.Application.Contracts.Repositories;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleenTeeth.Persistence.Repositories
{
    public class DentalOfficeRepository : Repository<DentalOffice> , IDentalOfficeRepository
    {
        private readonly CleanTeethDbContext _context;
        public DentalOfficeRepository(CleanTeethDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
