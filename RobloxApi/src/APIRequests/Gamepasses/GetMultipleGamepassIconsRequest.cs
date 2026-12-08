using System.Text.Json.Serialization;
using RobloxCloudApi.APIRequests.Abstractions;
using RobloxCloudApi.APITypes;
using RobloxCloudApi.APITypes.RobloxObjects.Badges;
using RobloxCloudApi.APITypes.TypeBases;

namespace RobloxCloudApi.APIRequests.Badges;

[NoAuth]
[UserCookieAuth]
internal class GetMultipleGamepassIconsRequest : RequestBase<V1ListResponse<RobloxIconData>>
{
    [JsonIgnore] public override HttpMethod HttpMethod { get; } = HttpMethod.Get;

    [JsonIgnore] public override string RequestPath => "https://thumbnails.roblox.com/v1/game-passes";

    [QueryParameter("gamePassIds")]
    [JsonIgnore]
    public long[]? GamepassIds { get; set; }

    [QueryParameter("size")] [JsonIgnore] public string? Size => "150x150"; // the only value in documentation

    [QueryParameter("isCircular")]
    [JsonIgnore]
    public bool IsCircular { get; set; } = true;

    /// <summary>
    ///     Supported formats: PNG, WEBP
    /// </summary>
    [JsonIgnore]
    public RobloxThumbnailFormat Format { get; set; } = RobloxThumbnailFormat.PNG;

    [QueryParameter("format")]
    [QueryEnumToString]
    [JsonIgnore]
    public string FormatString
    {
        get
        {
            var strFormat = Format.ToString();
            return char.ToUpper(strFormat[0]) + strFormat.Substring(1).ToLower();
        }
    }
}