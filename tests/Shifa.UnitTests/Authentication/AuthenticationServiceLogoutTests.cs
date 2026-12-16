
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Shifa.Application.Interfaces.Authentication;
using Shifa.Application.DTOs.Authentication;
using Shifa.Infrastructure.Authentication;
using Shifa.Infrastructure.Identity;
using Shifa.Infrastructure.Persistence;

namespace Shifa.UnitTests.Authentication;

public class AuthenticationServiceLogoutTests
{
    [Fact]
    public async Task LogoutAsync_ShouldReturnFalse_WhenTokenDoesNotExist()
    {
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();
        refreshService
            .Setup(x => x.HashToken("unknown-token"))
            .Returns("unknown-hash");

        var jwtService = new Mock<IJwtTokenService>();
        var options = Options.Create(new JwtOptions());

        var dbOptions = new DbContextOptionsBuilder<ShifaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w =>
                w.Ignore(
                    Microsoft.EntityFrameworkCore.Diagnostics
                        .InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        await using var context = new ShifaDbContext(dbOptions);

        var familyLock = new Mock<IRefreshTokenFamilyLock>();

        var service = new AuthenticationService(
            userManager.Object,
            jwtService.Object,
            refreshService.Object,
            familyLock.Object,
            options,
            context,
            signInManager.Object);

        var result = await service.LogoutAsync(new LogoutRequest
        {
            RefreshToken = "unknown-token"
        });

        Assert.False(result);
    }

    [Fact]
    public async Task LogoutAsync_ShouldRevokeToken_WhenTokenIsActive()
    {
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();
        refreshService
            .Setup(x => x.HashToken("valid-token"))
            .Returns("valid-hash");

        var jwtService = new Mock<IJwtTokenService>();
        var options = Options.Create(new JwtOptions());

        await using var connection = new SqliteConnection(
            "Data Source=:memory:");

        await connection.OpenAsync();

        var dbOptions = new DbContextOptionsBuilder<ShifaDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new ShifaDbContext(dbOptions);

        await context.Database.EnsureCreatedAsync();

        // Create the user first to satisfy the SQLite foreign key.
        var testUser = new ApplicationUser
        {
            Id = 1,
            UserName = "logout.test",
            NormalizedUserName = "LOGOUT.TEST",
            Email = "logout.test@shifa.test",
            NormalizedEmail = "LOGOUT.TEST@SHIFA.TEST",
            FirstName = "Logout",
            LastName = "Test",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(testUser);
        await context.SaveChangesAsync();

        // Now create the refresh token for the existing user.
        var storedToken = new RefreshToken
        {
            UserId = testUser.Id,
            TokenHash = "valid-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        context.RefreshTokens.Add(storedToken);
        await context.SaveChangesAsync();

        var familyLock = new Mock<IRefreshTokenFamilyLock>();

        familyLock
            .Setup(x => x.AcquireAsync(It.IsAny<Guid>()))
            .Returns(Task.CompletedTask);

        var service = new AuthenticationService(
            userManager.Object,
            jwtService.Object,
            refreshService.Object,
            familyLock.Object,
            options,
            context,
            signInManager.Object);

        var result = await service.LogoutAsync(new LogoutRequest
        {
            RefreshToken = "valid-token"
        });

        await context.Entry(storedToken).ReloadAsync();

        Assert.True(result);
        Assert.NotNull(storedToken.RevokedAt);
        Assert.False(storedToken.IsActive);

        familyLock.Verify(
            x => x.AcquireAsync(storedToken.FamilyId),
            Times.Once);
    }

    private static Mock<UserManager<ApplicationUser>> CreateUserManager()
    {
        var userStore = new Mock<IUserStore<ApplicationUser>>();

        return new Mock<UserManager<ApplicationUser>>(
            userStore.Object,
            null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private static Mock<SignInManager<ApplicationUser>> CreateSignInManager(
        UserManager<ApplicationUser> userManager)
    {
        return new Mock<SignInManager<ApplicationUser>>(
            userManager,
            Mock.Of<IHttpContextAccessor>(),
            Mock.Of<IUserClaimsPrincipalFactory<ApplicationUser>>(),
            Options.Create(new IdentityOptions()),
            Mock.Of<ILogger<SignInManager<ApplicationUser>>>(),
            Mock.Of<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>(),
            Mock.Of<IUserConfirmation<ApplicationUser>>());
    }
}
