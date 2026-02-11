using MarcasAutos.Domain.Contracts;
using MarcasAutos.Domain.Entities;

namespace MarcasAutos.Application.Services;

public class MarcaAutoService(IUnitOfWork unitOfWork):IMarcaAutoService
{
    public async Task<IEnumerable<MarcaAuto?>> GetAllMarcaAutos(bool trackChanges, CancellationToken c)
    {
        return await unitOfWork.MarcaAutosRepository.GetAll(trackChanges, c);
    }

    public async Task<MarcaAuto?> GetMarcaAutoById(Guid id, bool trackChanges, CancellationToken c)
    {
        return await  unitOfWork.MarcaAutosRepository.GetById(id, trackChanges, c);
    }
}