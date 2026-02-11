using MarcasAutos.Domain.Entities;

namespace MarcasAutos.Domain.Contracts;

public interface IMarcaAutosRepository
{
    Task<IEnumerable<MarcaAuto?>> GetAll(bool trackChanges, CancellationToken c);
    Task<MarcaAuto?> GetById(Guid id, bool trackChanges, CancellationToken c);
}