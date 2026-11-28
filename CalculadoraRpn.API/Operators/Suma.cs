namespace CalculadoraRpn.API.Operators;

public class Suma : OperadorBase
{
    public Suma() : base("+", "Suma")
    {
    }

    public override decimal Aplicar(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        return operandoIzquierdo + operandoDerecho;
    }

    public override string ObtenerDescripcion()
    {
        return "Suma (+): suma el operando izquierdo y el operando derecho (a + b).";
    }
}
