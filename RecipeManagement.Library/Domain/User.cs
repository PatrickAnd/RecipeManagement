namespace RecipeManagement.Library.Domain;

internal class User
{
    private User() { }

    internal User(string username, string passwordHash)
    {
        Username = username;
        PasswordHash = passwordHash;
    }

    public Guid Id { get; private set; }

    public bool IsSystemAccount { get; private set; }

    public string Username { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public bool HasPassword => PasswordHash.Length > 0;

    public ICollection<Recipe> Recipes { get; private set; } = [];

    public ICollection<Category> Categories { get; private set; } = [];

    public ICollection<RecipeFavorite> FavoriteRecipes { get; private set; } = [];

    public void MarkAsSystemAccount() => IsSystemAccount = true;

    public void ChangePasswordHash(string passwordHash) => PasswordHash = passwordHash;
}
