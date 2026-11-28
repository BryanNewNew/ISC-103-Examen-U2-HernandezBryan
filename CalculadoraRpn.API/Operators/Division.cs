namespace CalculadoraRpn.API.Operators;

public class Division : OperadorBase
{
    public Division() : base("/", "División")
    {
    }

    public override decimal Aplicar(decimal operandoIzquierdo, decimal operandoDerecho)
    {
        if (operandoDerecho == 0m)
        {
            throw new DivideByZeroException("Error por división entre cero: el divisor no puede ser cero.");
        }

        return operandoIzquierdo / operandoDerecho;
    }

    public override string ObtenerDescripcion()
    {
        return "División (/): divide el operando izquierdo entre el operando derecho (a / b); el divisor no puede ser cero.";
    }
}
