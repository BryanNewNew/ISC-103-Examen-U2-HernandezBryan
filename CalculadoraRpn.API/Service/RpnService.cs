using System.Globalization;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services;

public class RpnService : IRpnService
{
    private readonly Dictionary<string, IOperador> _operadoresPorSimbolo;

    public RpnService(IEnumerable<IOperador> operadores)
    {
        _operadoresPorSimbolo = operadores.ToDictionary(op => op.Simbolo, op => op);
    }

    public IEnumerable<IOperador> ObtenerOperadoresSoportados()
    {
        return _operadoresPorSimbolo.Values;
    }

    public ResultadoEvaluacionRpn Evaluar(string expresion)
    {
        var respuesta = new ResultadoEvaluacionRpn();

        if (string.IsNullOrWhiteSpace(expresion))
        {
            respuesta.EsValida = false;
            respuesta.MensajeError = "Error: la expresión está vacía.";
            return respuesta;
        }

        string[] tokens = expresion.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0)
        {
            respuesta.EsValida = false;
            respuesta.MensajeError = "Error: la expresión está vacía.";
            return respuesta;
        }

        var pila = new Stack<decimal>();
        int orden = 0;

        foreach (string token in tokens)
        {
            orden++;

            if (decimal.TryParse(
                token,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal numero))
            {
                pila.Push(numero);
                respuesta.Pasos.Add(new PasoEvaluacion
                {
                    Orden = orden,
                    Token = token,
                    PilaDespues = FormatearPila(pila)
                });
                continue;
            }

            if (_operadoresPorSimbolo.TryGetValue(token, out IOperador? operador))
            {
                if (pila.Count < 2)
                {
                    respuesta.EsValida = false;
                    respuesta.MensajeError = $"Error por operandos insuficientes al procesar el token '{token}'.";
                    return respuesta;
                }

                decimal operandoDerecho = pila.Pop();
                decimal operandoIzquierdo = pila.Pop();

                try
                {
                    decimal resultadoOperacion = operador.Aplicar(operandoIzquierdo, operandoDerecho);
                    pila.Push(resultadoOperacion);

                    respuesta.Pasos.Add(new PasoEvaluacion
                    {
                        Orden = orden,
                        Token = token,
                        PilaDespues = FormatearPila(pila)
                    });
                }
                catch (DivideByZeroException)
                {
                    respuesta.EsValida = false;
                    respuesta.MensajeError = "Error por división entre cero.";
                    return respuesta;
                }
                catch (Exception ex)
                {
                    respuesta.EsValida = false;
                    respuesta.MensajeError = $"Error al aplicar el operador '{token}': {ex.Message}";
                    return respuesta;
                }

                continue;
            }

            respuesta.EsValida = false;
            respuesta.MensajeError = $"Error por token desconocido: '{token}'.";
            return respuesta;
        }

        if (pila.Count != 1)
        {
            respuesta.EsValida = false;
            respuesta.MensajeError = "Error por valores sobrantes en la pila al finalizar la evaluación.";
            return respuesta;
        }

        respuesta.EsValida = true;
        respuesta.Resultado = pila.Pop();
        return respuesta;
    }

    private static string FormatearPila(Stack<decimal> pila)
    {
        var elementos = pila.Reverse().Select(n => n.ToString(CultureInfo.InvariantCulture));
        return $"[{string.Join(", ", elementos)}]";
    }
}
