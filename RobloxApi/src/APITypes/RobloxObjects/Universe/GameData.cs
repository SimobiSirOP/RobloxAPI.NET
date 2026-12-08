using System.Text.Json.Serialization;

namespace RobloxCloudApi.APITypes.RobloxObjects.Universe;


/*
 * {
      "id": 0,
      "rootPlaceId": 0,
      "name": "string",
      "description": "string",
      "sourceName": "string",
      "sourceDescription": "string",
      "creator": {
        "id": 0,
        "name": "string",
        "type": "string",
        "isRNVAccount": true,
        "hasVerifiedBadge": true
      },
      "price": 0,
      "allowedGearGenres": [
        "string"
      ],
      "allowedGearCategories": [
        "string"
      ],
      "isGenreEnforced": true,
      "copyingAllowed": true,
      "playing": 0,
      "visits": 0,
      "maxPlayers": 0,
      "created": "2026-12-07T12:26:06.375Z",
      "updated": "2026-12-07T12:26:06.375Z",
      "studioAccessToApisAllowed": true,
      "createVipServersAllowed": true,
      "universeAvatarType": 1,
      "genre": "string",
      "genre_l1": "string",
      "genre_l2": "string",
      "untranslated_genre_l1": "string",
      "isAllGenre": true,
      "isFavoritedByUser": true,
      "favoritedCount": 0,
      "licenseDescription": "string",
      "refundLink": "string",
      "localizedFiatPrice": "string",
      "refundPolicy": {
        "policyText": "string",
        "learnMoreBaseUrl": "string",
        "locale": "string",
        "articleId": "string"
      },
      "canonicalUrlPath": "string",
      "isContentRestricted": true,
      "creationSource": "string",
      "isOfficiallyLicensed": true,
      "isCommunityLicensed": true
    }
 */


public class GameData
{
  [JsonPropertyName("id")]
  public long UniverseId { get; set; }
  
  [JsonPropertyName("rootPlaceId")]
  public long RootPlaceId { get; set; }
  
  [JsonPropertyName("name")]
  public string? Name { get; set; }
  
  [JsonPropertyName("description")]
  public string? Description { get; set; }
  
  [JsonPropertyName("sourceName")]
  public string? SourceName { get; set; }
  
  [JsonPropertyName("sourceDescription")]
  public string? SourceDescription { get; set; }

  [JsonPropertyName("creator")]
  public UniverseCreator? Creator { get; set; }

  [JsonPropertyName("price")]
  public int? Price { get; set; }

  [JsonPropertyName("allowedGearGenres")]
  public List<string>? AllowedGearGenres { get; set; }

  [JsonPropertyName("allowedGearCategories")]
  public List<string>? AllowedGearCategories { get; set; }

  [JsonPropertyName("isGenreEnforced")]
  public bool IsGenreEnforced { get; set; }

  [JsonPropertyName("copyingAllowed")]
  public bool CopyingAllowed { get; set; }

  [JsonPropertyName("playing")]
  public int Playing { get; set; }

  [JsonPropertyName("visits")]
  public long Visits { get; set; }

  [JsonPropertyName("maxPlayers")]
  public int MaxPlayers { get; set; }

  [JsonPropertyName("created")]
  public DateTime Created { get; set; }

  [JsonPropertyName("updated")]
  public DateTime Updated { get; set; }

  [JsonPropertyName("studioAccessToApisAllowed")]
  public bool StudioAccessToApisAllowed { get; set; }

  [JsonPropertyName("createVipServersAllowed")]
  public bool CreateVipServersAllowed { get; set; }

  [JsonPropertyName("universeAvatarType")]
  public string? UniverseAvatarType { get; set; }

  [JsonPropertyName("genre")]
  public string? Genre { get; set; }

  [JsonPropertyName("genre_l1")]
  public string? GenreL1 { get; set; }

  [JsonPropertyName("genre_l2")]
  public string? GenreL2 { get; set; }

  [JsonPropertyName("untranslated_genre_l1")]
  public string? UntranslatedGenreL1 { get; set; }

  [JsonPropertyName("isAllGenre")]
  public bool IsAllGenre { get; set; }

  [JsonPropertyName("isFavoritedByUser")]
  public bool IsFavoritedByUser { get; set; }

  [JsonPropertyName("favoritedCount")]
  public long FavoritedCount { get; set; }

  [JsonPropertyName("licenseDescription")]
  public string? LicenseDescription { get; set; }

  [JsonPropertyName("refundLink")]
  public string? RefundLink { get; set; }

  [JsonPropertyName("localizedFiatPrice")]
  public string? LocalizedFiatPrice { get; set; }

  [JsonPropertyName("refundPolicy")]
  public RefundPolicyData? RefundPolicy { get; set; }

  [JsonPropertyName("canonicalUrlPath")]
  public string? CanonicalUrlPath { get; set; }

  [JsonPropertyName("isContentRestricted")]
  public bool IsContentRestricted { get; set; }

  [JsonPropertyName("creationSource")]
  public string? CreationSource { get; set; }

  [JsonPropertyName("isOfficiallyLicensed")]
  public bool IsOfficiallyLicensed { get; set; }

  [JsonPropertyName("isCommunityLicensed")]
  public bool IsCommunityLicensed { get; set; }

  public class RefundPolicyData
  {
    [JsonPropertyName("policyText")]
    public string? PolicyText { get; set; }

    [JsonPropertyName("learnMoreBaseUrl")]
    public string? LearnMoreBaseUrl { get; set; }

    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    [JsonPropertyName("articleId")]
    public string? ArticleId { get; set; }
  }

  public class UniverseCreator
  {
    [JsonPropertyName("id")]
    public long Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("type")]
    public string Type { get; set; }
    
    [JsonPropertyName("isRNVAccount")]
    public bool IsRNVAccount { get; set; }
    
    [JsonPropertyName("hasVerifiedBadge")]
    public bool HasVerifiedBadge { get; set; }
  }
  
}