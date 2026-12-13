using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Exceptions;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Services;

internal class CategoryService(ICategoryRepository categoryRepo, IUserRepository userRepo) : ICategoryService
{
    /// <inheritdoc />
    public async Task<CategoryDto> CreateAsync(Guid userId, CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var category = await MapToDomainAsync(userId, dto, cancellationToken: cancellationToken);
        var createdCategory = await categoryRepo.AddAsync(category, cancellationToken);
        return Mapper.ToDto(createdCategory);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> UpdateAsync(Guid userId, Guid id, CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var existingCategory = await categoryRepo.GetByIdAsync(id, userId, cancellationToken);

        var updatedCategory = await MapToDomainAsync(userId, dto, id, cancellationToken);
        var savedCategory = await categoryRepo.UpdateAsync(existingCategory, updatedCategory, cancellationToken);
        return Mapper.ToDto(savedCategory);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepo.GetByIdAsync(id, userId, cancellationToken);

        await categoryRepo.DeleteAsync(category, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepo.GetByIdAsync(id, userId, cancellationToken);

        return Mapper.ToDto(category);
    }

    /// <inheritdoc />
    public async Task<CategoryDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepo.GetByNameAsync(name, cancellationToken);
        if (category == null)
            return null;
        if (category.User.Id != userId)
            throw new AccessDeniedException("User does not have permission to view this category.");

        return Mapper.ToDto(category);
    }

    private async Task<Category> MapToDomainAsync(Guid userId, CreateCategoryDto dto, Guid? id = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Category name cannot be blank.", nameof(dto));

        var user = await userRepo.GetByIdAsync(userId, cancellationToken);
        return Mapper.ToDomain(dto, user, id);
    }
}
