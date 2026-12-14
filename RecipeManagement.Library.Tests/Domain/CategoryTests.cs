using FluentAssertions;
using RecipeManagement.Library.Domain;

namespace RecipeManagement.Library.Tests.Domain;

[TestFixture]
public class CategoryTests
{
    [Test]
    public void UpdateFromChangesNameAndDescriptionButPreservesIdentityAndOwner()
    {
        // Arrange
        var user = new User("category-owner", "password-hash");
        var id = Guid.NewGuid();
        var category = new Category(id, user, "Original", "Before");
        var updated = new Category(Guid.NewGuid(), new User("other", "password-hash"), "Renamed", "After");

        // Act
        category.UpdateFrom(updated);

        // Assert
        category.Id.Should().Be(id);
        category.User.Should().BeSameAs(user);
        category.Name.Should().Be("Renamed");
        category.Description.Should().Be("After");
    }
}
