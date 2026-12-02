using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleenTeeth.Persistence
{
    public class CleanTeethDbContext : DbContext
    {
        public CleanTeethDbContext(DbContextOptions<CleanTeethDbContext> options) : base(options)
        {
        }

        protected CleanTeethDbContext()
        {
        }

        public DbSet<DentalOffice> DentalOffices { get; set; }
    }
}
