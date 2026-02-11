using MarcasAutos.Domain.Contracts;
using MarcasAutos.InfraStructure.Context;

namespace MarcasAutos.InfraStructure.Repositories;

public class UnitOfWork(RepositoryContext repositoryContext):IUnitOfWork
{
    private readonly Lazy<IMarcaAutosRepository> _marcaAutosRepository = new(() => new MarcaAutoRepository(repositoryContext));
    
    public IMarcaAutosRepository MarcaAutosRepository => _marcaAutosRepository.Value;
    
    public async Task SaveChangesAsync() => await repositoryContext.SaveChangesAsync();
}