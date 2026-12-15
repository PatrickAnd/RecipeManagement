using Microsoft.Extensions.Logging;
using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;
using RecipeManagement.Library.Logging;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;
using RecipeManagement.Library.Services.Validation;

namespace RecipeManagement.Library.Services;

internal class CategoryService(ICategoryRepository categoryRepo, IUserRepository userRepo,
    IInputValidator<CreateCategoryDto> categoryValidator, ILogger<CategoryService> logger) : ICategoryService
{
    /// <inheritdoc />
    public async Task<CategoryDto> CreateAsync(AuthenticatedUser user, CreateCategoryDto category, CancellationToken token = default)
    {
        var input = categoryValidator.Normalize(category);
        var newCategory = await MapToDomainAsync(user, input, token: token);
        var createdCategory = await categoryRepo.AddAsync(newCategory, token);
        return Mapper.ToDto(createdCategory);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> UpdateAsync(AuthenticatedUser user, Guid categoryId, CreateCategoryDto category, CancellationToken token = default)
    {
        var input = categoryValidator.Normalize(category);
        var existingCategory = await GetOwnCategoryAsync(user, categoryId, token);

        var updatedCategory = await MapToDomainAsync(user, input, categoryId, token);
        var savedCategory = await categoryRepo.UpdateAsync(existingCategory, updatedCategory, token);
        return Mapper.ToDto(savedCategory);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(AuthenticatedUser user, Guid categoryId, CancellationToken token = default)
    {
        var category = await GetOwnCategoryAsync(user, categoryId, token);
        await categoryRepo.DeleteAsync(category, token);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> GetAsync(AuthenticatedUser user, Guid categoryId, CancellationToken token = default)
    {
        await userRepo.GetRegisteredAsync(user, token);
        var category = await categoryRepo.GetByIdAsync(categoryId, token);

        return Mapper.ToDto(category);
    }

    /// <inheritdoc />
    public async Task<CategoryDto?> GetByNameAsync(AuthenticatedUser user, string name, CancellationToken token = default)
    {
        var categoryName = TextRules.Lookup(name, nameof(name));
        await userRepo.GetRegisteredAsync(user, token);
        var category = await categoryRepo.GetByNameAsync(categoryName, token);

        return category == null ? null : Mapper.ToDto(category);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(AuthenticatedUser user, CancellationToken token = default)
    {
        await userRepo.GetRegisteredAsync(user, token);
        var categories = await categoryRepo.GetAllAsync(token);
        return [.. categories.Select(Mapper.ToDto)];
    }

    private async Task<Category> GetOwnCategoryAsync(AuthenticatedUser user, Guid categoryId, CancellationToken token)
    {
        await userRepo.GetRegisteredAsync(user, token);
        var category = await categoryRepo.GetByIdAsync(categoryId, token);
        if (category.User.Id != user.Id)
        {
            Log.CategoryAccessDenied(logger, user.Id, category.Id, category.User.Id);
            throw new AccessDeniedException(
                $"Category '{category.Name}' can only be changed or deleted by the user who created it.");
        }

        return category;
    }

    private async Task<Category> MapToDomainAsync(AuthenticatedUser user, CreateCategoryDto dto, Guid? id = null,
        CancellationToken token = default)
    {
        var account = await userRepo.GetRegisteredAsync(user, token);
        return Mapper.ToDomain(dto, account, id);
    }
}
