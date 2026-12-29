using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupplyChain.Application.Interfaces;
using SupplyChain.Domain.Entities;
using SupplyChain.Infrastructure.Data;
using SupplyChain.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SupplyChain.Infrastructure
{
    public static class DependencyInjection
    {
      public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(

                configuration.GetConnectionString("DefaultConnection")
                )
            );
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            return services;
        }
    }
}
