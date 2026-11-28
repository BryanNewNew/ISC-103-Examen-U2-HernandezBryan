using System.Text.Json.Serialization;

namespace CalculadoraRpn.API.Dtos;

public class ResponseDto<T>
{
    public bool Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    [JsonIgnore]
    public int StatusCode { get; set; }
}
