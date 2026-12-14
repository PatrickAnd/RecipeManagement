namespace RecipeManagement.Library.Domain;

internal class RecipeFavorite
{
    private RecipeFavorite() { }

    internal RecipeFavorite(User user, Recipe recipe)
    {
        User = user;
        Recipe = recipe;
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public User User { get; private set; } = null!;

    public Guid RecipeId { get; private set; }

    public Recipe Recipe { get; private set; } = null!;
}
