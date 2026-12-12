using RecipeManagement.Library.Contracts;
using RecipeManagement.Library.Domain;
using RecipeManagement.Library.Persistence.Repositories;
using RecipeManagement.Library.Services.Mapping;

namespace RecipeManagement.Library.Services;

internal class CategoryService(ICategoryRepository categoryRepo, IUserRepository userRepo) : ICategoryService
{
    public async Task<CategoryDto> CreateAsync(Guid userId, CategoryDto dto, CancellationToken cancellationToken = default)
    {
        var category = await MapToDomainAsync(userId, dto, cancellationToken: cancellationToken);
        var createdCategory = await categoryRepo.AddAsync(category, cancellationToken);
        return Mapper.ToDto(createdCategory);
    }
    public async Task<CategoryDto> UpdateAsync(Guid userId, Guid id, CategoryDto dto, CancellationToken cancellationToken = default)
    {
        var existingCategory = await categoryRepo.GetByIdAsync(id, cancellationToken);
        if (existingCategory.User.Id != userId)
            throw new InvalidOperationException("User does not have permission to update this category.");

        var updatedCategory = await MapToDomainAsync(userId, dto, id, cancellationToken);
        var savedCategory = await categoryRepo.UpdateAsync(existingCategory, updatedCategory, cancellationToken);
        return Mapper.ToDto(savedCategory);
    }

    public async Task DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepo.GetByIdAsync(id, cancellationToken);
        if (category.User.Id != userId)
            throw new InvalidOperationException("User does not have permission to delete this category.");

        await categoryRepo.DeleteAsync(id, cancellationToken);
    }

    public async Task<CategoryDto> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepo.GetByIdAsync(id, cancellationToken) ?? throw new InvalidOperationException("Category not found.");
        if (category.User.Id != userId)
            throw new InvalidOperationException("User does not have permission to view this category.");

        return Mapper.ToDto(category);
    }

    public async Task<CategoryDto?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepo.GetByNameAsync(name, cancellationToken);
        if (category == null)
            return null;
        if (category.User.Id != userId)
            throw new InvalidOperationException("User does not have permission to view this category.");

        return Mapper.ToDto(category);
    }

    private async Task<Category> MapToDomainAsync(Guid userId, CategoryDto dto, Guid? id = null,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepo.GetByIdAsync(userId, cancellationToken);
        return Mapper.ToDomain(dto, user, id);
    }
}
