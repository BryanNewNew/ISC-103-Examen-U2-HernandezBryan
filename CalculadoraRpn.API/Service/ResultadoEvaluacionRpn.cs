namespace CalculadoraRpn.API.Services;

public class ResultadoEvaluacionRpn
{
    public bool EsValida { get; set; }
    public decimal? Resultado { get; set; }
    public string? MensajeError { get; set; }
    public List<PasoEvaluacion> Pasos { get; set; } = new();
}
