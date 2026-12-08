using System.Text.Json.Serialization;
using RobloxCloudApi.APIRequests.Abstractions;

namespace RobloxCloudApi.APIRequests.Badges;

internal class DeleteGamepassLocalizedIconRequest : RequestBase<object>
{
    [JsonIgnore] public override HttpMethod HttpMethod { get; } = HttpMethod.Delete;

    [JsonIgnore]
    public override string RequestPath =>
        $"https://apis.roblox.com/legacy-game-internationalization/v1/game-passes/{GamepassId}/icons/language-codes/{LanguageCode}";

    [JsonIgnore] public long GamepassId { get; set; }

    [JsonIgnore] public string? LanguageCode { get; set; }
}