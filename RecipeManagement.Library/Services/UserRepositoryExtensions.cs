using RecipeManagement.Library.Persistence.Repositories;

namespace RecipeManagement.Library.Services;

internal static class UserRepositoryExtensions
{
    public static async Task<Guid> ResolveOwnerIdAsync(this IUserRepository users, Guid userId, Guid? ownerId,
        CancellationToken token)
    {
        await users.GetByIdAsync(userId, token);
        if (ownerId is null || ownerId == userId)
            return userId;

        var owner = await users.GetByIdAsync(ownerId.Value, token);
        return owner.Id;
    }
}
