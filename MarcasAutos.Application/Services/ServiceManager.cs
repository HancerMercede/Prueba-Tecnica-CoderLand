using MarcasAutos.Domain.Contracts;

namespace MarcasAutos.Application.Services;

public class ServiceManager (IUnitOfWork unitOfWork): IServiceManager
{
    private readonly Lazy<IMarcaAutoService> _marcaAutoService = new(()=> new MarcaAutoService(unitOfWork));
    
    public IMarcaAutoService MarcaAutoService => _marcaAutoService.Value;
}