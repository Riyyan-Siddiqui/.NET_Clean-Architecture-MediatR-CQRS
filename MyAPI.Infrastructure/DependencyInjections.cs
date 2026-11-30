using Microsoft.Extensions.DependencyInjection;
using MyAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyAPI.Core.Options;
using MyAPI.Application.Interfaces;
using MyAPI.Infrastructure.Repositories;

namespace MyAPI.Infrastructure
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
        {
            services.AddDbContext<AppDBContext>((serviceprovider, options) => options.
            UseSqlServer(serviceprovider.GetRequiredService<IOptionsMonitor<ConnectionStringOptions>>().CurrentValue.DefaultConnection));

            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            return services;
        }
    }
}
