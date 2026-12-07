using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleenTeeth.Persistence.Repositories;
using CleenTeeth.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleenTeeth.Persistence
{
    public static class RegisterPersistenceServices
    {
        public static IServiceCollection AddPersistenceService(this IServiceCollection services)
        {
            services.AddDbContext<CleanTeethDbContext>(opt =>
            {
                opt.UseSqlServer("Server=localhost;Database=CleanTeeth;Integrated Security=True;TrustServerCertificate=True;");
            });

            services.AddScoped<IDentalOfficeRepository, DentalOfficeRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWorkEFCore>();

            services.AddScoped<IPatientRepository, PatientRepository>();

            return services;
        }
    }
}
