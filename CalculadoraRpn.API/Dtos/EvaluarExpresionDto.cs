using System.ComponentModel.DataAnnotations;

namespace CalculadoraRpn.API.Dtos;

public class EvaluarExpresionDto
{
    [Required(ErrorMessage = "La expresión es obligatoria.")]
    [StringLength(200, ErrorMessage = "La expresión no puede superar los 200 caracteres.")]
    public string Expresion { get; set; } = string.Empty;
}
