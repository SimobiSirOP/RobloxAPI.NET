using System.Text.Json.Serialization;
using RobloxCloudApi.APIRequests.Abstractions;
using RobloxCloudApi.APITypes.RobloxObjects.Users;
using RobloxCloudApi.APITypes.TypeBases;

namespace RobloxCloudApi.APIRequests.UsersApi;

internal class SearchUsersByKeywordsRequest : V1ListRequest<V1ListResponse<RobloxUser>>
{
    [JsonIgnore]
    public override HttpMethod HttpMethod => HttpMethod.Get;

    [JsonIgnore]
    public override string RequestPath => "https://users.roblox.com/v1/users/search";


    [QueryParameter("keyword")] public string Keyword { get; set; } = "";
    
    /// <summary>
    /// Allowed values: 10, 25, 50, 100
    /// </summary>
    [QueryParameter("limit")] public long Limit { get; set; } = 10;
    
}