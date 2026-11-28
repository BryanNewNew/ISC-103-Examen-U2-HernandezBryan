namespace CalculadoraRpn.API.Operators;

public class Resta : OperadorBase
{
    public Resta() : base("-", "Resta")
    {
    }

    public override decimal Aplicar(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        return operandoIzquierdo - operandoDerecho;
    }

    public override string ObtenerDescripcion()
    {
        return "Resta (-): resta el operando derecho al operando izquierdo (a - b).";
    }
}
