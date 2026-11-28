namespace CalculadoraRpn.API.Dtos;

public class OperacionHistorialDto
{
    public Guid Id { get; set; }
    public string Expresion { get; set; } = string.Empty;
    public decimal? Resultado { get; set; }
    public bool EsValida { get; set; }
    public string? MensajeError { get; set; }
    public DateTime FechaCreacion { get; set; }
}
