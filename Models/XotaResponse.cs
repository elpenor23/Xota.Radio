using System.Text.Json.Serialization;

namespace Xota.Radio.Models;

public class XotaResponse
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }
    [JsonPropertyName("source")]
    public string Source { get; set; } = string.Empty;
    [JsonPropertyName("band")]
    public int Band { get; set; }
    [JsonPropertyName("frequency")]
    public string Frequency { get; set; } = string.Empty;
    [JsonPropertyName("locationDetails")]
    public string LocationDetails { get; set; } = string.Empty;
    [JsonPropertyName("locationCode")]
    public string LocationCode { get; set; } = string.Empty;
    [JsonPropertyName("activatorCallsign")]
    public string ActivatorCallsign { get; set; } = string.Empty;
    [JsonPropertyName("spotDateTime")]
    public DateTime SpotDateTime { get; set; }
    [JsonPropertyName("activatorName")]
    public string ActivatorName { get; set; } = string.Empty;
    [JsonPropertyName("mode")]
    public string Mode { get; set; } = string.Empty;
}
