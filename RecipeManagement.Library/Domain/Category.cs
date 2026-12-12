namespace RecipeManagement.Library.Domain;

internal class Category
{
    private Category() { }

    internal Category(Guid id, User user, string name, string description)
    {
        Id = id;
        User = user;
        Name = name;
        Description = description;
    }

    public Guid Id { get; init; }

    public User User { get; init; } = null!;

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public void UpdateFrom(Category updatedCategory)
    {
        Name = updatedCategory.Name;
        Description = updatedCategory.Description;
    }
}
