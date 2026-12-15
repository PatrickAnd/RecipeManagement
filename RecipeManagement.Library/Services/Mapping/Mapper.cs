using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Services.Mapping;

internal static class Mapper
{
    /// <summary>
    /// Ohne <paramref name="id"/> bleibt die ID leer, und EF Core erzeugt sie beim Anlegen; beim Aktualisieren wird die
    /// vorhandene ID übernommen.
    /// </summary>
    public static Recipe ToDomain(CreateRecipeDto dto, User user, IReadOnlyList<Category> categories,
        IReadOnlyList<Ingredient> ingredients, Guid? id = null) =>
        new(id ?? default,
            user,
            dto.Name,
            dto.Description,
            [.. dto.PreparationSteps],
            [.. dto.RecipeIngredients.Select(i => ToDomain(i, ingredients.First(ing => ing.Id == i.Ingredient)))],
            [.. categories]);

    private static RecipeIngredient ToDomain(CreateRecipeIngredientDto dto, Ingredient ingredient) =>
        new(ingredient, dto.Quantity, ToDomain(dto.Unit));

    private static Unit ToDomain(UnitDto dto) => dto switch
    {
        UnitDto.Gram => Unit.Gram,
        UnitDto.Kilogram => Unit.Kilogram,
        UnitDto.Milliliter => Unit.Milliliter,
        UnitDto.Liter => Unit.Liter,
        UnitDto.Teaspoon => Unit.Teaspoon,
        UnitDto.Tablespoon => Unit.Tablespoon,
        UnitDto.Piece => Unit.Piece,
        _ => throw new ArgumentOutOfRangeException(nameof(dto), dto, null)
    };

    public static Ingredient ToDomain(CreateIngredientDto dto) => new(dto.Name, dto.Description);

    /// <summary>
    /// Ohne <paramref name="id"/> bleibt die ID leer, und EF Core erzeugt sie beim Anlegen; beim Aktualisieren wird die
    /// vorhandene ID übernommen.
    /// </summary>
    public static Category ToDomain(CreateCategoryDto dto, User user, Guid? id = null) =>
        new(id ?? default, user, dto.Name, dto.Description);

    public static AuthenticatedUser ToAuthenticatedUser(User domain) => new(domain.Id, domain.Username);

    public static UserDto ToDto(User domain) =>
        new() { Id = domain.Id, Username = domain.Username };

    public static RecipeDto ToDto(Recipe domain) =>
        new()
        {
            Id = domain.Id,
            Name = domain.Name,
            Description = domain.Description,
            PreparationSteps = [.. domain.PreparationSteps],
            RecipeIngredients = [.. domain.RecipeIngredients.OrderBy(ri => ri.Ingredient.Name).Select(ToDto)],
            Categories = [.. domain.Categories.OrderBy(c => c.Name).Select(ToDto)],
            Owner = ToDto(domain.User)
        };

    private static RecipeIngredientDto ToDto(RecipeIngredient domain) => new()
    {
        Ingredient = ToDto(domain.Ingredient),
        Quantity = domain.Quantity,
        Unit = ToDto(domain.Unit)
    };

    private static UnitDto ToDto(Unit domain) => domain switch
    {
        Unit.Gram => UnitDto.Gram,
        Unit.Kilogram => UnitDto.Kilogram,
        Unit.Milliliter => UnitDto.Milliliter,
        Unit.Liter => UnitDto.Liter,
        Unit.Teaspoon => UnitDto.Teaspoon,
        Unit.Tablespoon => UnitDto.Tablespoon,
        Unit.Piece => UnitDto.Piece,
        _ => throw new ArgumentOutOfRangeException(nameof(domain), domain, null)
    };

    public static IngredientDto ToDto(Ingredient domain) =>
        new()
        {
            Id = domain.Id,
            Name = domain.Name,
            Description = domain.Description
        };

    public static CategoryDto ToDto(Category domain) =>
        new()
        {
            Id = domain.Id,
            Name = domain.Name,
            Description = domain.Description,
            Owner = ToDto(domain.User)
        };
}
