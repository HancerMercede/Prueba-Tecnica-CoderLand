using System.Linq.Expressions;
using MarcasAutos.Domain.Contracts;
using MarcasAutos.InfraStructure.Context;
using Microsoft.EntityFrameworkCore;

namespace MarcasAutos.InfraStructure.Repositories;

public abstract class RepositoryBase<T>(RepositoryContext repositoryContext):IRepositoryBase<T> where T : class
{
    public IQueryable<T> FindAll(bool trackChanges, CancellationToken c)
    {
        return !trackChanges
            ? repositoryContext.Set<T>()
                .AsNoTracking()
            : repositoryContext.Set<T>();
    }

    public IQueryable<T> GetByCondiction(Expression<Func<T, bool>> expression, bool trackChanges, CancellationToken c)
    {
        return !trackChanges ? 
            repositoryContext.Set<T>()
                .Where(expression)
                .AsNoTracking()
            : repositoryContext.Set<T>()
                .Where(expression);
    }
}