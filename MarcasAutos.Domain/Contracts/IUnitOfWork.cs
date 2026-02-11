namespace MarcasAutos.Domain.Contracts;

public interface IUnitOfWork
{
    IMarcaAutosRepository MarcaAutosRepository { get; }
    
    Task SaveChangesAsync();
}