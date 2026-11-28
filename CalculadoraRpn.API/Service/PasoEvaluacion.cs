namespace CalculadoraRpn.API.Services;

public class PasoEvaluacion
{
    public int Orden { get; set; }
    public string Token { get; set; } = string.Empty;
    public string PilaDespues { get; set; } = string.Empty;
}
