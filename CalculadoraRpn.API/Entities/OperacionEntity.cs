using System.ComponentModel.DataAnnotations;

namespace CalculadoraRpn.API.Entities;

public class OperacionEntity : BaseEntity
{
    [Required]
    [MaxLength(200)]
    public string Expresion { get; set; } = string.Empty;

    public decimal? Resultado { get; set; }

    public bool EsValida { get; set; }

    public string? MensajeError { get; set; }

    public ICollection<PasoEntity> Pasos { get; set; } = new List<PasoEntity>();
}
