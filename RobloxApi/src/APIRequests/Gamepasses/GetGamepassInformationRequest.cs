using System.Text.Json.Serialization;
using RobloxCloudApi.APIRequests.Abstractions;
using RobloxCloudApi.APITypes.RobloxObjects.Badges;
using RobloxCloudApi.APITypes.RobloxObjects.DeveloperProducts;

namespace RobloxCloudApi.APIRequests.Badges;

internal class GetGamepassInformationRequest : RequestBase<RobloxDeveloperProduct>
{
    [JsonIgnore] public override HttpMethod HttpMethod => HttpMethod.Get;

    [JsonIgnore] public override string RequestPath => $"https://badges.roblox.com/v1/game-passes/{GamepassId}/product-info";

    [JsonIgnore] public long GamepassId { get; set; }
}