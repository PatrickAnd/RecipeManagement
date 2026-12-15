using FluentAssertions;
using RecipeManagement.Library.Exceptions;

namespace RecipeManagement.Library.IntegrationTests;

[TestFixture]
public class FirstStartTests : IntegrationTestBase
{
    [Test]
    public async Task AdminPasswordIsSetOnceAndKeptAcrossRestarts()
    {
        // Act
        var requiredOnFirstStart = await StepAsync(app => app.Initializer.RequiresAdminPasswordAsync());
        var startWithoutPassword = await CaptureFailureAsync(() => StepAsync(app => app.Initializer.InitializeAsync()));
        var startWithInvalidPassword = await CaptureFailureAsync(() =>
            StepAsync(app => app.Initializer.InitializeAsync("short")));
        await StepAsync(app => app.Initializer.InitializeAsync(AdminPassword));
        await RestartAsync();
        var requiredAfterRestart = await StepAsync(app => app.Initializer.RequiresAdminPasswordAsync());
        await StepAsync(app => app.Initializer.InitializeAsync("ignored-admin-password"));
        var admin = await StepAsync(app => app.Users.AuthenticateAsync("admin", AdminPassword));
        var ignoredPassword = await CaptureFailureAsync(() =>
            StepAsync(app => app.Users.AuthenticateAsync("admin", "ignored-admin-password")));

        // Assert
        requiredOnFirstStart.Should().BeTrue();
        startWithoutPassword.Should().BeOfType<InvalidOperationException>();
        startWithInvalidPassword.Should().BeOfType<ArgumentException>();
        requiredAfterRestart.Should().BeFalse();
        admin.Username.Should().Be("admin");
        ignoredPassword.Should().BeOfType<AuthenticationFailedException>();
    }
}
