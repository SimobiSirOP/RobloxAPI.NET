using System.Text.Json;
using System.Text.Json.Serialization;
using RobloxCloudApi.Helpers.JsonConverters;

namespace RobloxCloudApi.APITypes.RobloxObjects.DeveloperProducts;

public class RobloxDeveloperProduct
{
    [JsonPropertyName("ProductType")]
    public string? ProductType { get; set; }
    
    [JsonPropertyName("AssetId")]
    public long AssetId { get; set; }
    
    [JsonPropertyName("AssetTypeId")]
    public long AssetTypeId { get; set; }
    
    [JsonPropertyName("ProductId")]
    public long Id { get; set; }

    [JsonPropertyName("Name")] public string? Name { get; set; }
    
    [JsonPropertyName("Description")] public string? Description { get; set; }

    [JsonPropertyName("Creator")] public ProductCreator Creator { get; set; }
    
    [JsonPropertyName("created")]
    [JsonConverter(typeof(DateTimeIso8601Converter))]
    public DateTimeOffset Created { get; set; }

    [JsonPropertyName("updated")]
    [JsonConverter(typeof(DateTimeIso8601Converter))]
    public DateTimeOffset Updated { get; set; }
    
    [JsonPropertyName("IconImageAssetId")]
    public long IconImageAssetId { get; set; }
    
    public long? PriceInRobux { get; set; }
    
    public long? PriceInTickets { get; set; }
    
    public long Sales { get; set; }
    
    public bool IsNew { get; set; }
    
    public bool IsForSale { get; set; }
    
    public bool IsPublicDomain { get; set; }

    public bool IsLimited { get; set; }

    public bool IsLimitedUnique { get; set; }

    public long? Remaining { get; set; }
    
    public long MinimumMembershipLevel { get; set; }
    
    public JsonElement PriceDiscountDetails { get; set; }

    public class ProductCreator
    {
        [JsonPropertyName("Id")]
        public long Id { get; set; }
        
        [JsonPropertyName("Name")]
        public string? Name { get; set; }
        
        [JsonPropertyName("CreatorType")]
        public string? CreatorType { get; set; }
        
        [JsonPropertyName("CreatorTargetId")]
        public long CreatorTargetId { get; set; }
    }
}

