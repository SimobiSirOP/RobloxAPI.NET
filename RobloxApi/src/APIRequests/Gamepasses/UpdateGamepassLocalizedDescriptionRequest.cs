using System.Text.Json.Serialization;
using RobloxCloudApi.APIRequests.Abstractions;

namespace RobloxCloudApi.APIRequests.Badges;

internal class UpdateGamepassLocalizedDescriptionRequest : RequestBase<string>
{
    [JsonIgnore] public override HttpMethod HttpMethod { get; } = HttpMethod.Patch;

    [JsonIgnore]
    public override string RequestPath =>
        $"https://apis.roblox.com/legacy-game-internationalization/v1/game-passes/{GamepassId}/description/language-codes/{LanguageCode}";

    [JsonIgnore] public long GamepassId { get; set; }

    [JsonIgnore] public string? LanguageCode { get; set; }

    [JsonPropertyName("description")] public string? Description { get; set; }
}