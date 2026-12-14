using FluentAssertions;
using RecipeManagement.Library.Services.Security;

namespace RecipeManagement.Library.Tests.Services.Security;

[TestFixture]
public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new(iterations: 1_000);

    [Test]
    public void VerifyAcceptsOnlyTheHashedPassword()
    {
        // Arrange
        var hash = _hasher.Hash("correct-password");

        // Act
        var correct = _hasher.Verify("correct-password", hash);
        var wrong = _hasher.Verify("Correct-password", hash);

        // Assert
        correct.Should().BeTrue();
        wrong.Should().BeFalse();
    }

    [Test]
    public void HashUsesARandomSalt()
    {
        // Act
        var first = _hasher.Hash("same-password");
        var second = _hasher.Hash("same-password");

        // Assert
        first.Should().NotBe(second);
        first.Should().StartWith("PBKDF2-SHA256.1000.");
    }

    [Test]
    public void VerifyUsesTheIterationsStoredInTheHash()
    {
        // Arrange
        var hash = _hasher.Hash("old-password");
        var strongerHasher = new Pbkdf2PasswordHasher(iterations: 2_000);

        // Act
        var result = strongerHasher.Verify("old-password", hash);

        // Assert
        result.Should().BeTrue();
    }

    [TestCase("")]
    [TestCase("PBKDF2-SHA256.1000.AAAA")]
    [TestCase("MD5.1000.AAAAAAAAAAAAAAAAAAAAAA==.AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [TestCase("PBKDF2-SHA256.many.AAAAAAAAAAAAAAAAAAAAAA==.AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [TestCase("PBKDF2-SHA256.0.AAAAAAAAAAAAAAAAAAAAAA==.AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [TestCase("PBKDF2-SHA256.1000.###.AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [TestCase("PBKDF2-SHA256.1000.AAAAAAAAAAAAAAAAAAAAAA==.AAAA")]
    public void VerifyRejectsEmptyOrMalformedHash(string passwordHash)
    {
        // Act
        var result = _hasher.Verify("any-password", passwordHash);

        // Assert
        result.Should().BeFalse();
    }
}
