using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MarcasAutos.Domain.Contracts;
using MarcasAutos.Domain.Dtos;
using MarcasAutos.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Moq;

namespace MarcaAutos.Test;

public class AutosTest
{
    [Fact]
    public async Task GetAutos_ShouldReturn200_WithData()
    {
        var autos = new[]
        {
            new MarcaAuto { Id = Guid.NewGuid(), Mark= "Toyota", Color = "Azul"},
            new MarcaAuto { Id = Guid.NewGuid(), Mark= "Honda", Color = "Blanco"},
            new MarcaAuto { Id = Guid.NewGuid(), Mark= "Nissan", Color = "Negro"}
        };

        var svc = new Mock<IMarcaAutoService>();
        svc.Setup(x => x.GetAllMarcaAutos(false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(autos);

        var manager = new Mock<IServiceManager>();
        manager.Setup(x => x.MarcaAutoService).Returns(svc.Object);

        var client = TestFactory.Create(manager.Object);

        var response = await client.GetAsync("/Autos");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
    [Fact]
    public async Task GetAutos_ShouldReturnEmptyList()
    {
        var svc = new Mock<IMarcaAutoService>();
        svc.Setup(x => x.GetAllMarcaAutos(false, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var manager = new Mock<IServiceManager>();
        manager.Setup(x => x.MarcaAutoService).Returns(svc.Object);

        var client = TestFactory.Create(manager.Object);

        var result = await client.GetFromJsonAsync<List<MarcaAutoDto>>("/Autos");

        result.Should().BeEmpty();
    }
    [Fact]
    public async Task GetAutoById_ShouldReturnAuto()
    {
        var id = Guid.NewGuid();

        var svc = new Mock<IMarcaAutoService>();
        svc.Setup(x => x.GetMarcaAutoById(id,false,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MarcaAuto { Id=id, Mark= "Mazda", Color = "Rojo"});

        var manager = new Mock<IServiceManager>();
        manager.Setup(x => x.MarcaAutoService).Returns(svc.Object);

        var client = TestFactory.Create(manager.Object);

        var result = await client.GetFromJsonAsync<MarcaAutoDto>($"/Autos/{id}");

        result!.FullName.Should().Be("Mazda Rojo");
    }

    [Fact]
    public async Task GetAutoById_ShouldReturn404_WhenNotExists()
    {
        var svc = new Mock<IMarcaAutoService>();
        svc.Setup(x => x.GetMarcaAutoById(It.IsNotIn<Guid>(),false,It.IsAny<CancellationToken>()))
            .ReturnsAsync((MarcaAuto)null);

        var manager = new Mock<IServiceManager>();
        manager.Setup(x => x.MarcaAutoService).Returns(svc.Object);

        var client = TestFactory.Create(manager.Object);

        var response = await client.GetAsync($"/Autos/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }


    private static class TestFactory
    {
        public static HttpClient Create(IServiceManager managerMock)
        {
            var factory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        services.AddSingleton(managerMock);
                    });
                });

            return factory.CreateClient();
        }
    }
}