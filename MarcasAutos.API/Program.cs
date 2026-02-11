using Mapster;
using MarcasAutos.API.Helpers;
using MarcasAutos.API.ServiceExtensionsConfiguration;
using MarcasAutos.Domain.Contracts;
using MarcasAutos.Domain.Dtos;
using MarcasAutos.InfraStructure.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configurations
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

// This code ensure when you run the app the migrations hit the db.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RepositoryContext>();
    db.Database.Migrate();
}

app.UseHttpsRedirection();

// EndPoints
app.MapGet("/Autos", async ([FromServices] IServiceManager manager, CancellationToken c) =>
{
    var autoDb = await manager.MarcaAutoService.GetAllMarcaAutos(false, c);
    var autosDto = autoDb.Adapt<IEnumerable<MarcaAutoDto>>();
    return autosDto;
}).WithName("GetAutos");

app.MapGet("/Autos/{Id}", async (Guid id, [FromServices] IServiceManager manager, CancellationToken c) =>
{
    var autoDb = await manager.MarcaAutoService.GetMarcaAutoById(id, trackChanges:false, c);
    
    if(autoDb is null)
        return Results.NotFound();
    
    return Results.Ok(autoDb.Adapt<MarcaAutoDto>());

}).WithName("GetAutoById");

app.Run();


