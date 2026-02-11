using Mapster;
using MarcasAutos.API.Helpers;
using MarcasAutos.API.ServiceExtensionsConfiguration;
using MarcasAutos.Domain.Contracts;
using MarcasAutos.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.ConfigureContext(builder.Configuration);

builder.Services.RegisterUnitOfWork();

builder.Services.RegisterServiceManager();

builder.Services.RegisterMapsterConfiguration();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapGet("/Autos", async ([FromServices] IServiceManager manager, CancellationToken c) =>
{
    var AutoDb = await manager.MarcaAutoService.GetAllMarcaAutos(false, c);
    var dtos = AutoDb.Adapt<IEnumerable<MarcaAutoDto>>();
    return dtos;
}).WithName("GetAutos");

app.Run();


