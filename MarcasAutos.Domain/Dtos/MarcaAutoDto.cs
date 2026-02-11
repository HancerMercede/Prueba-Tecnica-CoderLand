namespace MarcasAutos.Domain.Dtos;

public class MarcaAutoDto
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public DateTime Year { get; set; } 
}