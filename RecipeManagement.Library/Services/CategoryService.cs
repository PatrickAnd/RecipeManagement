using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Services;

internal class CategoryService(ICategoryRepository categoryRepo, IUserRepository userRepo,
    IInputValidator<CreateCategoryDto> categoryValidator) : ICategoryService
{
    /// <inheritdoc />
    public async Task<CategoryDto> CreateAsync(Guid userId, CreateCategoryDto category, CancellationToken token = default)
    {
        var input = categoryValidator.Normalize(category);
        var newCategory = await MapToDomainAsync(userId, input, token: token);
        var createdCategory = await categoryRepo.AddAsync(newCategory, token);
        return Mapper.ToDto(createdCategory);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> UpdateAsync(Guid userId, Guid categoryId, CreateCategoryDto category, CancellationToken token = default)
    {
        var input = categoryValidator.Normalize(category);
        var existingCategory = await GetOwnCategoryAsync(userId, categoryId, token);

        var updatedCategory = await MapToDomainAsync(userId, input, categoryId, token);
        var savedCategory = await categoryRepo.UpdateAsync(existingCategory, updatedCategory, token);
        return Mapper.ToDto(savedCategory);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid userId, Guid categoryId, CancellationToken token = default)
    {
        var category = await GetOwnCategoryAsync(userId, categoryId, token);
        await categoryRepo.DeleteAsync(category, token);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> GetAsync(Guid userId, Guid categoryId, CancellationToken token = default)
    {
        await userRepo.GetByIdAsync(userId, token);
        var category = await categoryRepo.GetByIdAsync(categoryId, token);

        return Mapper.ToDto(category);
    }

    /// <inheritdoc />
    public async Task<CategoryDto?> GetByNameAsync(Guid userId, string name, CancellationToken token = default)
    {
        var categoryName = TextRules.Lookup(name, nameof(name));
        await userRepo.GetByIdAsync(userId, token);
        var category = await categoryRepo.GetByNameAsync(categoryName, token);

        return category == null ? null : Mapper.ToDto(category);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(Guid userId, CancellationToken token = default)
    {
        await userRepo.GetByIdAsync(userId, token);
        var categories = await categoryRepo.GetAllAsync(token);
        return [.. categories.Select(Mapper.ToDto)];
    }

    private async Task<Category> GetOwnCategoryAsync(Guid userId, Guid categoryId, CancellationToken token)
    {
        await userRepo.GetByIdAsync(userId, token);
        var category = await categoryRepo.GetByIdAsync(categoryId, token);
        if (category.User.Id != userId)
            throw new AccessDeniedException(
                $"Category '{category.Name}' can only be changed or deleted by the user who created it.");

        return category;
    }

    private async Task<Category> MapToDomainAsync(Guid userId, CreateCategoryDto dto, Guid? id = null,
        CancellationToken token = default)
    {
        var user = await userRepo.GetByIdAsync(userId, token);
        return Mapper.ToDomain(dto, user, id);
    }
}
