using MarcasAutos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MarcasAutos.InfraStructure.EntityConfiguration;

public class MarcaAutoConfiguration:IEntityTypeConfiguration<MarcaAuto>
{
    public void Configure(EntityTypeBuilder<MarcaAuto> builder)
    {
        builder.HasData(
            new MarcaAuto
            {
                Id = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890"),
                Mark = "Toyota",
                Color = "Rojo",
                Year = new DateTime(2022, 1, 1, 0, 0, 0, DateTimeKind.Utc) 
            },
            new MarcaAuto
            {
                Id = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901"),
                Mark = "Honda",
                Color = "Blanco",
                Year = new DateTime(2021, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new MarcaAuto
            {
                Id = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012"),
                Mark = "Ford",
                Color = "Azul",
                Year = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new MarcaAuto
            {
                Id = Guid.Parse("d4e5f6a7-b8c9-0123-defa-234567890123"),
                Mark = "Chevrolet",
                Color = "Negro",
                Year = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new MarcaAuto
            {
                Id = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"),
                Mark = "BMW",
                Color = "Gris",
                Year = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}