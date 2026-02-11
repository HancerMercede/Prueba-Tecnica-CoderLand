using System.Linq.Expressions;

namespace MarcasAutos.Domain.Contracts;

public interface IRepositoryBase<T> where T : class
{
    IQueryable<T> FindAll(bool trackChanges, CancellationToken c);
    IQueryable<T> GetByCondiction(Expression<Func<T, bool>> expression, bool  trackChanges, CancellationToken c);
}