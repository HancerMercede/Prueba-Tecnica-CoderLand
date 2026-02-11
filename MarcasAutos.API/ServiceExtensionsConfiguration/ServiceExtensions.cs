using MarcasAutos.Application.Services;
using MarcasAutos.Domain.Contracts;
using MarcasAutos.InfraStructure.Context;
using MarcasAutos.InfraStructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MarcasAutos.API.ServiceExtensionsConfiguration;

public static class ServiceExtensions
{
   extension(IServiceCollection services)
   {
      public void ConfigureContext(IConfiguration configuration)
      {
         services.AddDbContext<RepositoryContext>(opt =>
         {
            opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection"), 
               b => b.MigrationsAssembly("MarcasAutos.InfraStructure"));
         });
      }

      public void RegisterUnitOfWork()
      {
         services.AddScoped<IUnitOfWork, UnitOfWork>();
      }
      
      public void RegisterServiceManager()
      {
         services.AddScoped<IServiceManager, ServiceManager>();
      }
      
   }
}