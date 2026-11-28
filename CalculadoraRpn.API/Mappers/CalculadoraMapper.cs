using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Entities;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Mappers;

//Pasara las entidades a dto
public static class CalculadoraMapper
{
    public static OperacionHistorialDto ToHistorialDto(OperacionEntity entity)
    {
        return new OperacionHistorialDto
        {
            Id = entity.Id,
            Expresion = entity.Expresion,
            Resultado = entity.Resultado,
            EsValida = entity.EsValida,
            MensajeError = entity.MensajeError,
            FechaCreacion = entity.FechaCreacion
        };
    }

    public static OperacionDetalleDto ToDetalleDto(OperacionEntity entity)
    {
        return new OperacionDetalleDto
        {
            Id = entity.Id,
            Expresion = entity.Expresion,
            Resultado = entity.Resultado,
            EsValida = entity.EsValida,
            MensajeError = entity.MensajeError,
            FechaCreacion = entity.FechaCreacion,
            Pasos = entity.Pasos
                .OrderBy(p => p.Orden)
                .Select(p => new PasoDto
                {
                    Orden = p.Orden,
                    Token = p.Token,
                    PilaDespues = p.PilaDespues
                })
                .ToList()
        };
    }

    public static OperadorDto ToOperadorDto(IOperador operador)
    {
        return new OperadorDto
        {
            Simbolo = operador.Simbolo,
            Descripcion = operador.ObtenerDescripcion()
        };
    }
}
