using System.Reflection;
using MarcasAutos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarcasAutos.InfraStructure.Context;

public class RepositoryContext(DbContextOptions<RepositoryContext> options) : DbContext(options)
{
    public DbSet<MarcaAuto> MarcaAutos { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RepositoryContext).Assembly);
    }
}