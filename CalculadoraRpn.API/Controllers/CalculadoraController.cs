using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Entities;
using CalculadoraRpn.API.Mappers;
using CalculadoraRpn.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRpn.API.Controllers;

[ApiController]
[Route("api/calculadora")]
public class CalculadoraController : ControllerBase
{
    private readonly IOperacionService _operacionService;
    private readonly IRpnService _rpnService;

    public CalculadoraController(IOperacionService operacionService, IRpnService rpnService)
    {
        _operacionService = operacionService;
        _rpnService = rpnService;
    }

    [HttpPost("evaluar")]
    public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> Evaluar([FromBody] EvaluarExpresionDto dto)
    {
        OperacionEntity operacion = await _operacionService.EvaluarYGuardarAsync(dto.Expresion);
        OperacionDetalleDto detalleDto = CalculadoraMapper.ToDetalleDto(operacion);

        if (!operacion.EsValida)
        {
            var errorResponse = new ResponseDto<OperacionDetalleDto>
            {
                Status = StatusCodes.Status400BadRequest,
                Message = operacion.MensajeError ?? "La expresión RPN es inválida.",
                Data = detalleDto
            };

            return BadRequest(errorResponse);
        }

        var okResponse = new ResponseDto<OperacionDetalleDto>
        {
            Status = StatusCodes.Status200OK,
            Message = "Expresión RPN evaluada correctamente.",
            Data = detalleDto
        };

        return Ok(okResponse);
    }

    [HttpGet("operaciones")]
    public async Task<ActionResult<ResponseDto<IEnumerable<OperacionHistorialDto>>>> ObtenerOperaciones()
    {
        IEnumerable<OperacionEntity> operaciones = await _operacionService.ObtenerHistorialAsync();
        IEnumerable<OperacionHistorialDto> historialDtos = operaciones.Select(CalculadoraMapper.ToHistorialDto).ToList();

        var response = new ResponseDto<IEnumerable<OperacionHistorialDto>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Historial de operaciones obtenido correctamente.",
            Data = historialDtos
        };

        return Ok(response);
    }

    [HttpGet("operaciones/{id:guid}")]
    public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> ObtenerOperacionPorId(Guid id)
    {
        OperacionEntity? operacion = await _operacionService.ObtenerPorIdAsync(id);

        if (operacion is null)
        {
            var notFoundResponse = new ResponseDto<OperacionDetalleDto>
            {
                Status = StatusCodes.Status404NotFound,
                Message = $"No se encontró la operación con id '{id}'.",
                Data = null
            };

            return NotFound(notFoundResponse);
        }

        var response = new ResponseDto<OperacionDetalleDto>
        {
            Status = StatusCodes.Status200OK,
            Message = "Operación obtenida correctamente.",
            Data = CalculadoraMapper.ToDetalleDto(operacion)
        };

        return Ok(response);
    }

    [HttpDelete("operaciones/{id:guid}")]
    public async Task<ActionResult<ResponseDto<object>>> EliminarOperacion(Guid id)
    {
        bool eliminada = await _operacionService.EliminarAsync(id);

        if (!eliminada)
        {
            var notFoundResponse = new ResponseDto<object>
            {
                Status = StatusCodes.Status404NotFound,
                Message = $"No se encontró la operación con id '{id}' para eliminar.",
                Data = null
            };

            return NotFound(notFoundResponse);
        }

        var response = new ResponseDto<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Operación eliminada correctamente.",
            Data = null
        };

        return Ok(response);
    }

    [HttpGet("operadores")]
    public ActionResult<ResponseDto<IEnumerable<OperadorDto>>> ObtenerOperadores()
    {
        IEnumerable<OperadorDto> operadores = _rpnService
            .ObtenerOperadoresSoportados()
            .Select(CalculadoraMapper.ToOperadorDto)
            .ToList();

        var response = new ResponseDto<IEnumerable<OperadorDto>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Operadores soportados obtenidos correctamente.",
            Data = operadores
        };

        return Ok(response);
    }
}
