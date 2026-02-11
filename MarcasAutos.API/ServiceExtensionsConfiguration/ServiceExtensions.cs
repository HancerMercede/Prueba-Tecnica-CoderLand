using MarcasAutos.Application.Services;
using MarcasAutos.Domain.Contracts;
using MarcasAutos.InfraStructure.Context;
using MarcasAutos.InfraStructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MarcasAutos.API.ServiceExtensionsConfiguration;

public static class ServiceExtensions
{
    public static void ConfigureContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RepositoryContext>(opt =>
        {
            opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly("MarcasAutos.InfraStructure"));
        });
    }

    public static void RegisterUnitOfWork(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }

    public static void RegisterServiceManager(this IServiceCollection services)
    {
        services.AddScoped<IServiceManager, ServiceManager>();
    }
}