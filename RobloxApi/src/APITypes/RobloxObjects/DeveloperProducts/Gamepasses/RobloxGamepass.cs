using System.Text.Json.Serialization;
using RobloxCloudApi.Helpers.JsonConverters;

namespace RobloxCloudApi.APITypes.RobloxObjects.Gamepasses;

public class RobloxGamepass
{
    [JsonPropertyName("id")] public long Id { get; set; }
    
    [JsonPropertyName("productId")] public long ProductId { get; set; }

    [JsonPropertyName("name")] public string? Name { get; set; }
    
    [JsonPropertyName("description")] public string? Description { get; set; }
    
    [JsonPropertyName("isForSale")] public bool IsForSale { get; set; }

    [JsonPropertyName("displayName")] public string? DisplayName { get; set; }

    [JsonPropertyName("displayDescription")]
    public string? DisplayDescription { get; set; }
    
    [JsonPropertyName("displayIconImageId")]
    public long? DisplayIconImageId { get; set; }

    [JsonPropertyName("created")]
    [JsonConverter(typeof(DateTimeIso8601Converter))]
    public DateTimeOffset Created { get; set; }

    [JsonPropertyName("updated")]
    [JsonConverter(typeof(DateTimeIso8601Converter))]
    public DateTimeOffset Updated { get; set; }
}