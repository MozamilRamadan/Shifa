
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Shifa.Application.DTOs.Authentication;
using Shifa.Application.Interfaces.Authentication;
using Shifa.Infrastructure.Authentication;
using Shifa.Infrastructure.Identity;
using Shifa.Infrastructure.Persistence;

namespace Shifa.UnitTests.Authentication;

public class AuthenticationServiceRefreshRotationTests
{
    [Fact]
    public async Task RefreshTokenAsync_ShouldRotateToken_WhenTokenIsActive()
    {
        await using var connection = new SqliteConnection(
            "Data Source=:memory:");

        await connection.OpenAsync();

        var dbOptions = new DbContextOptionsBuilder<ShifaDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new ShifaDbContext(dbOptions);

        await context.Database.EnsureCreatedAsync();

        var user = new ApplicationUser
        {
            Id = 1,
            UserName = "refresh.test",
            NormalizedUserName = "REFRESH.TEST",
            Email = "refresh.test@shifa.test",
            NormalizedEmail = "REFRESH.TEST@SHIFA.TEST",
            FirstName = "Refresh",
            LastName = "Test",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var familyId = Guid.NewGuid();

        var oldToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash = "old-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        context.RefreshTokens.Add(oldToken);
        await context.SaveChangesAsync();

        var userManager = CreateUserManager();

        userManager
            .Setup(x => x.FindByIdAsync("1"))
            .ReturnsAsync(user);

        userManager
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Patient" });

        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();

        refreshService
            .Setup(x => x.HashToken("old-token"))
            .Returns("old-hash");

        refreshService
            .Setup(x => x.GenerateRefreshToken())
            .Returns("new-token");

        refreshService
            .Setup(x => x.HashToken("new-token"))
            .Returns("new-hash");

        refreshService
            .Setup(x => x.ProtectToken("new-token"))
            .Returns("protected-new-token");

        var jwtService = new Mock<IJwtTokenService>();

        jwtService
            .Setup(x => x.GenerateAccessToken(
                user.Id,
                user.Email!,
                It.IsAny<IList<string>>()))
            .Returns("new-access-token");

        var familyLock = new Mock<IRefreshTokenFamilyLock>();

        familyLock
            .Setup(x => x.AcquireAsync(familyId))
            .Returns(Task.CompletedTask);

        var service = new AuthenticationService(
            userManager.Object,
            jwtService.Object,
            refreshService.Object,
            familyLock.Object,
            Options.Create(new JwtOptions
            {
                AccessTokenExpirationMinutes = 15,
                RefreshTokenExpirationDays = 7
            }),
            context,
            signInManager.Object);

        var result = await service.RefreshTokenAsync(
            new RefreshTokenRequest
            {
                RefreshToken = "old-token"
            });

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.UserId);
        Assert.Equal("new-access-token", result.AccessToken);
        Assert.Equal("new-token", result.RefreshToken);
        Assert.Contains("Patient", result.Roles);

        var storedOldToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "old-hash");

        var storedNewToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "new-hash");

        Assert.NotNull(storedOldToken.RevokedAt);
        Assert.Equal(
            "protected-new-token",
            storedOldToken.ReplacementTokenProtected);

        Assert.Null(storedNewToken.RevokedAt);
        Assert.Equal(familyId, storedNewToken.FamilyId);
        Assert.Equal(user.Id, storedNewToken.UserId);

        Assert.Equal(
            2,
            await context.RefreshTokens.CountAsync());

        familyLock.Verify(
            x => x.AcquireAsync(familyId),
            Times.Once);

        refreshService.Verify(
            x => x.GenerateRefreshToken(),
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
