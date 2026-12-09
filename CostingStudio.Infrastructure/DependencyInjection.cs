
using CostingStudio.Application.Abstractions;
using CostingStudio.Infrastructure.Persistance;
using CostingStudio.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CostingStudio.Infrastructure;

public static class DependencyInjection {
    public static IServiceCollection AddInfrastructure (this IServiceCollection services, IConfiguration configuration){
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Database connection string is missing.");

        services.AddDbContext<ProjectCostingDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<ICostCategoryRepository, CostCategoryRepository>();

        return services;
    }
}