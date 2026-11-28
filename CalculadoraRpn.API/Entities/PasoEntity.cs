using System.ComponentModel.DataAnnotations;

namespace CalculadoraRpn.API.Entities;

public class PasoEntity : BaseEntity
{
    public int Orden { get; set; }

    [Required]
    public string Token { get; set; } = string.Empty;

    [Required]
    public string PilaDespues { get; set; } = string.Empty;

    public Guid OperacionId { get; set; }

    public OperacionEntity Operacion { get; set; } = null!;
}
