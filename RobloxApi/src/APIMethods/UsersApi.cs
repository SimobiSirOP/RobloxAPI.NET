using JetBrains.Annotations;
using RobloxCloudApi.APIRequests.UsersApi;
using RobloxCloudApi.APIRequests.UsersApi.Restrictions;
using RobloxCloudApi.APITypes;
using RobloxCloudApi.APITypes.Operations;
using RobloxCloudApi.APITypes.RobloxGeneralTypes;
using RobloxCloudApi.APITypes.RobloxObjects.Thumbnails;
using RobloxCloudApi.APITypes.RobloxObjects.Users;
using RobloxCloudApi.APITypes.TypeBases;
using RobloxCloudApi.Helpers;

namespace RobloxCloudApi;

[PublicAPI]
public class UsersApi : RobloxClientMethodsBase
{
    public UsersApi(IRobloxApiClient client) : base(client)
    {
    }


    /// <summary>
    ///     Use this method to get a list of RobloxUsers from a list of Usernames
    /// </summary>
    /// <param name="usernames">An array of roblox user usernames</param>
    /// <param name="excludeBannedUsers">Should it include banned users in search or not</param>
    /// <returns>An array of <see cref="RobloxUser" /></returns>
    public async Task<V1ListResponse<RobloxUser>> GetUsersFromUsernames(
        string[] usernames,
        bool excludeBannedUsers = true
    )
    {
        return (await _client.ThrowIfNull().SendRequest(new GetUsersFromUsernamesRequest
        {
            Usernames = usernames,
            ExcludeBannedUsers = excludeBannedUsers
        }))!;
    }

    /// <summary>
    ///     Use this method to get a user from Roblox username
    /// </summary>
    /// <param name="username">A Roblox user Username</param>
    /// <returns>A instance of <see cref="RobloxUser" /></returns>
    public async Task<RobloxUser?> GetUserFromUsername(
        string username)
    {
        var robloxUsers = (await GetUsersFromUsernames([username])).List;
        if (robloxUsers!.Length == 0)
            return null;
        // Validating, because it also checks for previous usernames
        foreach (var robloxUser in robloxUsers)
            if (string.Equals(robloxUser.Username, username, StringComparison.InvariantCultureIgnoreCase))
                return robloxUser;
        return null;
    }

    /// <summary>
    ///     Use this method to get a Roblox Users from array of userIds
    /// </summary>
    /// <param name="userIds">An array of Roblox user IDs</param>
    /// <param name="excludeBannedUsers">Should it include banned users in search or not</param>
    /// <returns>An array of <see cref="RobloxUser" /></returns>
    public async Task<RobloxUser[]> GetUsersFromIds(
        long[] userIds,
        bool excludeBannedUsers = true)
    {
        return (await _client.ThrowIfNull().SendRequest(new GetUsersFromIdsRequest
        {
            UserIds = userIds,
            ExcludeBannedUsers = excludeBannedUsers
        }))!;
    }

    /// <summary>
    ///     Use this method to get full info of a User
    /// </summary>
    /// <param name="userId">A Roblox user id</param>
    /// <returns>An instance of <see cref="RobloxFullUser" /></returns>
    public async Task<RobloxFullUser> GetUserFullFromId(
        long userId)
    {
        return (await _client.ThrowIfNull().SendRequest(new GetUserFromIdRequest
        {
            UserId = userId
        }))!;
    }
    
    /// <inheritdoc cref="GetUserFullFromId"/>
    public async Task<RobloxFullUser> GetFullUserFromId(long userId) => await GetUserFullFromId(userId);

    /// <summary>
    /// Searches users by keyword
    /// </summary>
    /// <param name="keyword">Keyword to search by</param>
    /// <param name="limit">Limit. Available values: 10, 25, 50, 100</param>
    /// <param name="cursor">Cursor to the specified page</param>
    /// <returns>A v1 list of <see cref="RobloxUser"/></returns>
    public async Task<V1ListResponse<RobloxUser>> SearchUsersByKeyword(string keyword, long limit = 10,
        string? cursor = null)
    {
        return await _client.ThrowIfNull().SendRequest(new SearchUsersByKeywordsRequest()
        {
            Keyword = keyword,
            Limit = limit,
            Cursor = cursor
        })!;
    }
    
    
    /// <summary>
    ///     Generate a thumbnail for a user
    /// </summary>
    /// <param name="userId">A Roblox user id</param>
    /// <param name="size">A image size <see cref="RobloxThumbnailSize"/> </param>
    /// <param name="format">A JPG or PNG format of generated image</param>
    /// <param name="shape">A Round of Square shape of a image</param>
    /// <param name="shouldWait">Should this operation automatically wait for its end</param>
    /// <returns></returns>
    [Obsolete("Use Client.Thumbnails.GenerateUserThumbnail instead")]
    public async Task<ThumbnailOperation> GenerateUserThumbnail(
        long userId,
        RobloxThumbnailSize size = RobloxThumbnailSize.Size420,
        RobloxThumbnailFormat format = RobloxThumbnailFormat.PNG,
        RobloxThumbnailShape shape = RobloxThumbnailShape.ROUND,
        bool shouldWait = true)
    {
        return await _client.Thumbnails.GenerateUserThumbnail(userId, size, format, shape, shouldWait);
    }


    /// <summary>
    ///     Use this method to get one page of Restrictions
    /// </summary>
    /// <param name="universeId">A roblox universe id</param>
    /// <param name="maxPageSize">
    ///     Maximum size of a page, see
    ///     <see href="https://create.roblox.com/docs/cloud/reference/features/users#Cloud_ListUserRestrictions" />
    /// </param>
    /// <param name="pageToken">
    ///     A page token, can be null. see
    ///     <see href="https://create.roblox.com/docs/cloud/reference/features/users#Cloud_ListUserRestrictions" />
    /// </param>
    /// <returns>The array of <see cref="RestrictionList" /></returns>
    public async Task<RestrictionList> ListRestrictedUsersInUniverse(
        long universeId,
        int maxPageSize = 10,
        string? pageToken = null!)
    {
        var result = (await _client.ThrowIfNull().SendRequest(new ListUserRestrictionsRequest
        {
            UniverseId = universeId,
            MaxPageSize = maxPageSize,
            PageToken = pageToken
        }))!;
        return result;
    }
    
    /// <inheritdoc cref="ListRestrictedUsersInUniverse"/>
    public async Task<RestrictionList> ListUserRestrictions(long universeId,
        int maxPageSize = 10,
        string? pageToken = null!)
    {
        return await ListRestrictedUsersInUniverse(universeId, maxPageSize, pageToken);
    }

    /// <summary>
    /// Use this method to get logs of restrictions in the universe
    /// </summary>
    /// <param name="universeId">A corresponding universe id</param>
    /// <param name="maxPageSize">Maximum number of results to return</param>
    /// <param name="pageToken">A token to specify where to start paginating</param>
    /// <param name="filter">A filter to apply to the results. Supported values are: user, place.
    /// Supported operations: ==, &&
    /// Example: user == 'users/123' && place == 'places/456'</param>
    /// <returns>A list of restriction logs</returns>
    public async Task<RestrictionLogList> ListRestrictionLogs(long universeId,
        int maxPageSize = 10,
        string? pageToken = null,
        string? filter = null)
    {
        return (await _client.ThrowIfNull().SendRequest(new ListUserRestrictionLogsRequest()
        {
            Filter = filter,
            MaxPageSize = maxPageSize,
            UniverseId = universeId,
            PageToken = pageToken   
        }))!;
    }
    
    /// <summary>
    /// Use this method to get restriction logs by user
    /// </summary>
    /// <param name="userId">A corresponding user id to filter by</param>
    /// <param name="universeId">A corresponding universe id</param>
    /// <param name="maxPageSize">Maximum number of results to return</param>
    /// <param name="pageToken">A token to specify where to start paginating</param>
    /// <returns>A list of restriction logs</returns>
    public async Task<RestrictionLogList> ListRestrictionLogsByUser(long universeId,
        long userId,
        int maxPageSize = 10,
        string? pageToken = null)
    {
        var filter = $"user == 'users/{userId}'";
        return await ListRestrictionLogs(universeId, maxPageSize, pageToken, filter);
    }
    
    /// <summary>
    /// Use this method to get restriction logs by place
    /// </summary>
    /// <param name="placeId">A corresponding place id to filter by</param>
    /// <param name="universeId">A corresponding universe id</param>
    /// <param name="maxPageSize">Maximum number of results to return</param>
    /// <param name="pageToken">A token to specify where to start paginating</param>
    /// <returns>A list of restriction logs</returns>
    public async Task<RestrictionLogList> ListRestrictionLogsByPlace(long universeId,
        long placeId,
        int maxPageSize = 10,
        string? pageToken = null)
    {
        var filter = $"place == 'places/{placeId}'";
        return await ListRestrictionLogs(universeId, maxPageSize, pageToken, filter);
    }

    /// <summary>
    ///     Use this method to get specific player restrictions
    /// </summary>
    /// <param name="userId">A Roblox user id</param>
    /// <param name="universeId">A roblox universe id</param>
    /// <returns>A instance of <see cref="RestrictionData" /></returns>
    public async Task<RestrictionData> GetUserRestrictionsInUniverse(
        long userId,
        long universeId
    )
    {
        return (await _client.ThrowIfNull().SendRequest(new GetUserRestrictionsRequest
        {
            UniverseId = universeId,
            UserId = userId
        }))!;
    }

    /// <summary>
    ///     Use this method to change User restriction
    /// </summary>
    /// <param name="userId">A roblox player ID</param>
    /// <param name="universeId">A roblox universe ID</param>
    /// <param name="active">Is restriction active</param>
    /// <param name="duration">Duration of a restriction</param>
    /// <param name="displayReason">Public reason of a restriction</param>
    /// <param name="privateReason">Reason that only developers can see</param>
    /// <param name="excludeAlts">Should this restriction also apply to alt accounts</param>
    /// <param name="inherited">Should this restriction be inherited by other users</param>
    /// <returns>An Instance of <see cref="RestrictionData" /></returns>
    public async Task<RestrictionData> SetUserRestrictionsInUniverse(
        long userId,
        long universeId,
        bool active,
        RobloxDuration? duration,
        string displayReason,
        string? privateReason,
        bool excludeAlts = false,
        bool inherited = true)
    {
        var restriction = new GameJoinRestriction
        {
            Active = active,
            Duration = duration,
            DisplayReason = displayReason,
            PrivateReason = privateReason ?? displayReason,
            ExcludeAltAccounts = excludeAlts,
            Inherited = inherited
        };
        return (await _client.ThrowIfNull().SendRequest(new UpdateRestrictionRequest
        {
            GameJoinRestriction = restriction,
            UniverseId = universeId,
            UserId = userId
        }))!;
    }

    /// <summary>
    ///     Use this method to ban specific player from roblox universe
    /// </summary>
    /// <param name="userId">A Roblox user ID</param>
    /// <param name="universeId">A Roblox universe ID</param>
    /// <param name="duration">Duration of a ban in seconds</param>
    /// <param name="displayReason">Public reason of a ban</param>
    /// <param name="privateReason">A reason only for developers to see</param>
    /// <param name="excludeAlts">Should it ban alt accounts too or not</param>
    /// <returns>An Instance of <see cref="RestrictionData" /></returns>
    public async Task<RestrictionData> BanUserFromUniverse(
        long userId,
        long universeId,
        RobloxDuration? duration,
        string displayReason = "You have been banned!",
        string? privateReason = null,
        bool excludeAlts = false)
    {
        return await SetUserRestrictionsInUniverse(userId, universeId, true, duration,
            displayReason, privateReason ?? displayReason, excludeAlts);
    }

    /// <summary>
    ///     Use this method to unban specific player of roblox universe
    /// </summary>
    /// <param name="userId">A Roblox user ID</param>
    /// <param name="universeId">A Roblox universe ID</param>
    /// <param name="displayReason">An optional display reason of unban</param>
    /// <param name="privateReason">A reason only for developers to see</param>
    /// <returns>An Instance of <see cref="RestrictionData" /></returns>
    public async Task<RestrictionData> UnbanUserFromUniverse(
        long userId,
        long universeId,
        string displayReason = "",
        string? privateReason = null)
    {
        return await SetUserRestrictionsInUniverse(userId, universeId, false, null, displayReason,
            privateReason ?? displayReason);
    }
    
    
    
    
}