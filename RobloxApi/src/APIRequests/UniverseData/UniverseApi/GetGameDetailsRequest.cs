using RobloxCloudApi.APIRequests.Abstractions;
using RobloxCloudApi.APITypes.RobloxObjects.Universe;
using RobloxCloudApi.APITypes.TypeBases;

namespace RobloxCloudApi.APIRequests.UniverseData.UniverseApi;

[UserCookieAuth]
[NoAuth]
public class GetGameDetailsRequest : RequestBase<OldWrappedResponseBase<GameData>>
{
    public override HttpMethod HttpMethod => HttpMethod.Get;

    public override string RequestPath => "https://games.roblox.com/v1/games";
    
    [QueryParameter("universeIds")]
    public long[] UniverseIds { get; set; }
    
    [QueryParameter("fields", true)]
    public string? Fields { get; set; }
}