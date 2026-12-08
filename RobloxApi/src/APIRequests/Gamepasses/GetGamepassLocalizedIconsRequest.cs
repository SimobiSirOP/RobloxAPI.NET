using System.Text.Json.Serialization;
using RobloxCloudApi.APITypes.RobloxObjects.Badges;
using RobloxCloudApi.APITypes.TypeBases;

namespace RobloxCloudApi.APIRequests.Badges;

internal class GetGamepassIconsRequest : V1ListRequest<V1ListResponse<RobloxIconData>>
{
    [JsonIgnore] public override HttpMethod HttpMethod { get; } = HttpMethod.Get;

    [JsonIgnore]
    public override string RequestPath =>
        $"https://apis.roblox.com/legacy-game-internationalization/v1/game-passes/{GamepassId}/icons";

    [JsonIgnore] public long GamepassId { get; set; }
}