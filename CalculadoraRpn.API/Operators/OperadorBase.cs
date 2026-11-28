namespace CalculadoraRpn.API.Operators;

public abstract class OperadorBase : IOperador
{
    public string Simbolo { get; }
    public string Nombre { get; }

    protected OperadorBase(string simbolo, string nombre)
    {
        Simbolo = simbolo;
        Nombre = nombre;
    }

    public abstract decimal Aplicar(decimal operandoIzquierdo, decimal operandoDerecho);

    public virtual string ObtenerDescripcion()
    {
        return $"{Nombre} ({Simbolo}): aplica la operación sobre dos operandos decimales.";
    }
}
