using System.Text.Json.Serialization;
using RobloxCloudApi.APIRequests.Abstractions;
using RobloxCloudApi.APITypes.TypeBases;

namespace RobloxCloudApi.APIRequests.Badges;

[ApiTokenAuth]
internal class UpdateGamepassLocalizedNameRequest : RequestBase<string>
{
    [JsonIgnore] public override HttpMethod HttpMethod { get; } = HttpMethod.Post;

    [JsonIgnore]
    public override string RequestPath =>
        $"https://apis.roblox.com/legacy-game-internationalization/v1/game-passes/{GamepassId}/name/language-codes/{LanguageCode}";

    [JsonIgnore] public long GamepassId { get; set; }

    [JsonIgnore] public string? LanguageCode { get; set; }


    [JsonPropertyName("name")] public string? Name { get; set; }
}