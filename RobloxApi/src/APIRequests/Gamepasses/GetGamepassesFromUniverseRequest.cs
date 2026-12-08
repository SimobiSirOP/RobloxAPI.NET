using System.Text.Json.Serialization;
using RobloxCloudApi.APIRequests.Abstractions;
using RobloxCloudApi.APITypes.RobloxObjects.Badges;
using RobloxCloudApi.APITypes.RobloxObjects.Gamepasses;
using RobloxCloudApi.APITypes.TypeBases;

namespace RobloxCloudApi.APIRequests.Badges;

[UserCookieAuth]
[NoAuth]
internal class GetGamepassesFromUniverseRequest : ListRequestBase<V1ListResponse<RobloxGamepass>>
{
    [JsonIgnore] public override HttpMethod HttpMethod { get; } = HttpMethod.Get;

    [JsonIgnore] public override string RequestPath => $"https://apis.roblox.com/game-passes/v1/universes/{UniverseId}/game-passes";

    [JsonIgnore] public long UniverseId { get; set; }
}
