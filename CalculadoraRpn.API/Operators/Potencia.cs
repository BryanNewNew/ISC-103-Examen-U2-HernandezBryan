namespace CalculadoraRpn.API.Operators;

public class Potencia : OperadorBase
{
    public Potencia() : base("^", "Potencia")
    {
    }

    public override decimal Aplicar(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        double resultadoDouble = Math.Pow((double)operandoIzquierdo, (double)operandoDerecho);

        if (double.IsNaN(resultadoDouble) || double.IsInfinity(resultadoDouble))
        {
            throw new ArithmeticException("Error aritmético al calcular la potencia.");
        }
        //*Se me hace mas facil usar tipo Convert.To y a lo que quiero convertir 
        return Convert.ToDecimal(resultadoDouble);
    }

    public override string ObtenerDescripcion()
    {
        return "Potencia (^): eleva la base (operando izquierdo) a la potencia del exponente (operando derecho) (a ^ b).";
    }
}
