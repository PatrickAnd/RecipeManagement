using Microsoft.Extensions.Logging;

namespace RecipeManagement.Library.Logging;

internal static partial class Log
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information,
        Message = "Applied {Count} database migration(s): {Migrations}")]
    public static partial void MigrationsApplied(ILogger logger, int count, IEnumerable<string> migrations);

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "Created the system account {UserId}")]
    public static partial void SystemAccountCreated(ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3, Level = LogLevel.Information,
        Message = "Set the initial password of the system account {UserId}")]
    public static partial void SystemAccountPasswordSet(ILogger logger, Guid userId);

    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "User {UserId} created account {NewUserId}")]
    public static partial void UserCreated(ILogger logger, Guid userId, Guid newUserId);

    [LoggerMessage(EventId = 5, Level = LogLevel.Information, Message = "User {UserId} deleted account {TargetUserId}")]
    public static partial void UserDeleted(ILogger logger, Guid userId, Guid targetUserId);

    [LoggerMessage(EventId = 6, Level = LogLevel.Information, Message = "User {UserId} changed their password")]
    public static partial void PasswordChanged(ILogger logger, Guid userId);

    [LoggerMessage(EventId = 7, Level = LogLevel.Warning, Message = "Failed login for username {Username}")]
    public static partial void LoginFailed(ILogger logger, string username);

    [LoggerMessage(EventId = 8, Level = LogLevel.Warning,
        Message = "User {UserId} gave a wrong current password when changing their password")]
    public static partial void PasswordChangeRejected(ILogger logger, Guid userId);

    [LoggerMessage(EventId = 9, Level = LogLevel.Warning,
        Message = "User {UserId} was denied changing or deleting recipe {RecipeId} of user {OwnerId}")]
    public static partial void RecipeAccessDenied(ILogger logger, Guid userId, Guid recipeId, Guid ownerId);

    [LoggerMessage(EventId = 10, Level = LogLevel.Warning,
        Message = "User {UserId} was denied changing or deleting category {CategoryId} of user {OwnerId}")]
    public static partial void CategoryAccessDenied(ILogger logger, Guid userId, Guid categoryId, Guid ownerId);
}
