using System.Text.Json.Serialization;
using RobloxCloudApi.APIRequests.Abstractions;
using RobloxCloudApi.APITypes.TypeBases;

namespace RobloxCloudApi.APIRequests.Badges;

[ApiTokenAuth]
internal class UpdateGamepassLocalizedNameAndDescriptionRequest : RequestBase<string>
{
    [JsonIgnore] public override HttpMethod HttpMethod { get; } = HttpMethod.Post;

    [JsonIgnore]
    public override string RequestPath =>
        $"https://apis.roblox.com/legacy-game-internationalization/v1/game-passes/{GamepassId}/name-description/language-codes/{LanguageCode}";

    [JsonIgnore] public long GamepassId { get; set; }

    [JsonIgnore] public string? LanguageCode { get; set; }


    [JsonPropertyName("name")] public string? Name { get; set; }

    [JsonPropertyName("description")] public string? Description { get; set; }
}