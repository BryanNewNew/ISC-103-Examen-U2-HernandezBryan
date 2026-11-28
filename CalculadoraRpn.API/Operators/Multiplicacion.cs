namespace CalculadoraRpn.API.Operators;

public class Multiplicacion : OperadorBase
{
    public Multiplicacion() : base("*", "Multiplicación")
    {
    }

    public override decimal Aplicar(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        return operandoIzquierdo * operandoDerecho;
    }

    public override string ObtenerDescripcion()
    {
        return "Multiplicación (*): multiplica el operando izquierdo por el operando derecho (a * b).";
    }
}
