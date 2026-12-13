namespace RecipeManagement.Library.Domain;

internal class RecipeFavorite
{
    private RecipeFavorite() { }

    internal RecipeFavorite(User user, Recipe recipe)
    {
        User = user;
        Recipe = recipe;
    }

    public Guid Id { get; init; }

    public Guid UserId { get; init; }

    public User User { get; init; } = null!;

    public Guid RecipeId { get; init; }

    public Recipe Recipe { get; init; } = null!;
}
