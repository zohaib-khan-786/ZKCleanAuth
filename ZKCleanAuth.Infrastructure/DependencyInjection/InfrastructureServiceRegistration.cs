using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZKCleanAuth.Application.Interfaces;
using ZKCleanAuth.Infrastructure.Persistence;
using ZKCleanAuth.Infrastructure.Repositories;
using ZKCleanAuth.Infrastructure.Services;

namespace ZKCleanAuth.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAuthService, JwtService>();

            return services;
        }
    }
}
