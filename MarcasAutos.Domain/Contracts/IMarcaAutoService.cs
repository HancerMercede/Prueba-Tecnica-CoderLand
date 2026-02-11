using MarcasAutos.Domain.Entities;

namespace MarcasAutos.Domain.Contracts;

public interface IMarcaAutoService
{
    Task<IEnumerable<MarcaAuto?>> GetAllMarcaAutos(bool trackChanges, CancellationToken c);
    Task<MarcaAuto?> GetMarcaAutoById(Guid id, bool trackChanges, CancellationToken c);
}