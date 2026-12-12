using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Services.Mapping;

internal static class Mapper
{
    public static User ToDomain(UserDto dto) =>
        new() { Id = dto.Id, Username = dto.Username };

    public static Recipe ToDomain(CreateRecipeDto dto, User user, ICollection<Category> categories, ICollection<Ingredient> ingredients) =>
        new()
        {
            Name = dto.Name,
            Description = dto.Description,
            User = user,
            PreparationSteps = [.. dto.PreparationSteps],
            RecipeIngredients = [.. dto.RecipeIngredients.Select(i => ToDomain(i, ingredients.First(ing => ing.Id == i.Ingredient)))],
            Categories = [.. categories]
        };

    private static RecipeIngredient ToDomain(CreateRecipeIngredientDto dto, Ingredient ingredient) => new()
    {
        Ingredient = ingredient,
        Quantity = dto.Quantity,
        Unit = ToDomain(dto.Unit)
    };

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

    public static Ingredient ToDomain(IngredientDto dto) =>
        new()
        {
            Name = dto.Name,
            Description = dto.Description
        };

    public static Category ToDomain(CategoryDto dto, User user) =>
        new()
        {
            Name = dto.Name,
            Description = dto.Description,
            User = user
        };

    public static UserDto ToDto(User domain) =>
        new() { Id = domain.Id, Username = domain.Username };

    public static RecipeDto ToDto(Recipe domain) =>
        new()
        {
            Id = domain.Id,
            Name = domain.Name,
            Description = domain.Description,
            PreparationSteps = [.. domain.PreparationSteps],
            RecipeIngredients = [.. domain.RecipeIngredients.Select(ToDto)],
            Categories = [.. domain.Categories.Select(ToDto)]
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
            Description = domain.Description
        };
}
