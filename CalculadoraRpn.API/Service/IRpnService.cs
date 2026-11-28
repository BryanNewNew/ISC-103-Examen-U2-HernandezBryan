using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services;

public interface IRpnService
{
    ResultadoEvaluacionRpn Evaluar(string expresion);
    IEnumerable<IOperador> ObtenerOperadoresSoportados();
}
