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
        var existingCategory = await categoryRepo.GetByIdAsync(categoryId, userId, token);

        var updatedCategory = await MapToDomainAsync(userId, input, categoryId, token);
        var savedCategory = await categoryRepo.UpdateAsync(existingCategory, updatedCategory, token);
        return Mapper.ToDto(savedCategory);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid userId, Guid categoryId, CancellationToken token = default)
    {
        var category = await categoryRepo.GetByIdAsync(categoryId, userId, token);
        await categoryRepo.DeleteAsync(category, token);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> GetAsync(Guid userId, Guid categoryId, CancellationToken token = default)
    {
        var category = await categoryRepo.GetByIdAsync(categoryId, userId, token);

        return Mapper.ToDto(category);
    }

    /// <inheritdoc />
    public async Task<CategoryDto?> GetByNameAsync(Guid userId, string name, CancellationToken token = default)
    {
        var category = await categoryRepo.GetByNameAsync(TextRules.Lookup(name, nameof(name)), token);
        if (category == null)
            return null;
        if (category.User.Id != userId)
            throw new AccessDeniedException("User does not have permission to view this category.");

        return Mapper.ToDto(category);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(Guid userId, Guid? ownerId = null, CancellationToken token = default)
    {
        var categoryOwnerId = await userRepo.ResolveOwnerIdAsync(userId, ownerId, token);
        var categories = await categoryRepo.GetAllAsync(categoryOwnerId, token);
        return [.. categories.Select(Mapper.ToDto)];
    }

    private async Task<Category> MapToDomainAsync(Guid userId, CreateCategoryDto dto, Guid? id = null,
        CancellationToken token = default)
    {
        var user = await userRepo.GetByIdAsync(userId, token);
        return Mapper.ToDomain(dto, user, id);
    }
}
