namespace RecipeManagement.Library.Domain;

internal class Recipe
{
    private Recipe() { }

    internal Recipe(Guid id, User user, string name, string description,
        ICollection<string> preparationSteps, ICollection<RecipeIngredient> recipeIngredients,
        ICollection<Category> categories)
    {
        Id = id;
        User = user;
        Name = name;
        Description = description;
        PreparationSteps = preparationSteps;
        RecipeIngredients = recipeIngredients;
        Categories = categories;
    }

    public Guid Id { get; private set; }

    public User User { get; private set; } = null!;

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public ICollection<string> PreparationSteps { get; private set; } = [];

    public ICollection<RecipeIngredient> RecipeIngredients { get; private set; } = [];

    public ICollection<Category> Categories { get; private set; } = [];

    /// <summary>
    /// Übernimmt die Werte einer vom Service erstellten, nicht verfolgten Kopie. Zutaten und Kategorien werden in den
    /// vorhandenen, von EF Core verfolgten Collections ersetzt; entfernte Einträge löscht EF Core beim Speichern.
    /// </summary>
    public void UpdateFrom(Recipe updatedRecipe)
    {
        Name = updatedRecipe.Name;
        Description = updatedRecipe.Description;
        PreparationSteps = updatedRecipe.PreparationSteps;

        RecipeIngredients.Clear();
        foreach (var ingredient in updatedRecipe.RecipeIngredients)
            RecipeIngredients.Add(ingredient);

        Categories.Clear();
        foreach (var category in updatedRecipe.Categories)
            Categories.Add(category);
    }
}
