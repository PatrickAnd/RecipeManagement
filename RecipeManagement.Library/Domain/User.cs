namespace RecipeManagement.Library.Domain;

internal class User
{
    private User() { }

    internal User(string username) => Username = username;

    public Guid Id { get; init; }

    public bool IsSystemAccount { get; private set; }

    public string Username { get; init; } = string.Empty;

    public ICollection<Recipe> Recipes { get; init; } = [];

    public ICollection<Category> Categories { get; init; } = [];

    public ICollection<RecipeFavorite> FavoriteRecipes { get; init; } = [];

    public void MarkAsSystemAccount() => IsSystemAccount = true;
}
