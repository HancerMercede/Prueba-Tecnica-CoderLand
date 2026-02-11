using MarcasAutos.Domain.Contracts;
using MarcasAutos.Domain.Entities;
using MarcasAutos.InfraStructure.Context;
using Microsoft.EntityFrameworkCore;

namespace MarcasAutos.InfraStructure.Repositories;

public class MarcaAutoRepository(RepositoryContext repositoryContext) :RepositoryBase<MarcaAuto>(repositoryContext), IMarcaAutosRepository
{
    public async Task<IEnumerable<MarcaAuto?>> GetAll(bool trackChanges, CancellationToken c)
    {
        return await FindAll(trackChanges, c).ToListAsync(c);
    }

    public async Task<MarcaAuto?> GetById(Guid id, bool trackChanges, CancellationToken c)
    {
        return await GetByCondiction(m => m.Id == id, trackChanges, c)
            .SingleOrDefaultAsync(c)!;
    }
}