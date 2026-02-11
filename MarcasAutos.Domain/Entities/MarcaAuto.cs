namespace MarcasAutos.Domain.Entities;

public class MarcaAuto
{
    public Guid Id { get; set; }
    public string? Mark { get; set; }
    public string? Color { get; set; }
    public DateTime Year { get; set; }
}