using System.Reflection;
using Mapster;
using MarcasAutos.Domain.Dtos;
using MarcasAutos.Domain.Entities;

namespace MarcasAutos.API.Helpers;

public static class MapsterConfiguration
{
    public static void RegisterMapsterConfiguration(this IServiceCollection services)
    {
        TypeAdapterConfig<MarcaAuto, MarcaAutoDto>
            .NewConfig()
            .Map(dest => dest.FullName, src => string.Concat(src.Mark," ", src.Color));
        TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
    }
}