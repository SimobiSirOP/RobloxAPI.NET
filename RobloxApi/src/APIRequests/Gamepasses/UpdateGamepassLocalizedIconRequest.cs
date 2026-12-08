using System.Text.Json.Serialization;
using RobloxCloudApi.APIRequests.Abstractions;
using RobloxCloudApi.APITypes.TypeBases;

namespace RobloxCloudApi.APIRequests.Badges;

[ApiTokenAuth]
internal class UpdateGamepassLocalizedIconRequest : RequestBase<object>
{
    [JsonIgnore] public override HttpMethod HttpMethod { get; } = HttpMethod.Post;

    [JsonIgnore]
    public override string RequestPath =>
        $"https://apis.roblox.com/legacy-game-internationalization/v1/game-passes/{GamepassId}/icons/language-codes/{LanguageCode}";

    [JsonIgnore] public long GamepassId { get; set; }

    [JsonIgnore] public string? LanguageCode { get; set; }


    [JsonIgnore] public byte[]? Icon { get; set; }

    public override HttpContent? GetHttpContent()
    {
        var content = new MultipartFormDataContent();
        if (Icon == null)
            throw new ArgumentNullException(nameof(Icon));
        content.Add(new ByteArrayContent(Icon));

        return content;
    }
}