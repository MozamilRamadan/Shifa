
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

public class AuthenticationServiceRefreshGracePeriodTests
{
    [Fact]
    public async Task RefreshTokenAsync_ShouldReturnExistingReplacement_WhenOldTokenIsReusedWithinGracePeriod()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var dbOptions = new DbContextOptionsBuilder<ShifaDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new ShifaDbContext(dbOptions);
        await context.Database.EnsureCreatedAsync();

        var user = new ApplicationUser
        {
            Id = 1,
            UserName = "grace.test",
            NormalizedUserName = "GRACE.TEST",
            Email = "grace.test@shifa.test",
            NormalizedEmail = "GRACE.TEST@SHIFA.TEST",
            FirstName = "Grace",
            LastName = "Test",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var familyId = Guid.NewGuid();
        var revokedAt = DateTime.UtcNow.AddSeconds(-5);

        var oldToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash = "old-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            RevokedAt = revokedAt,
            ReplacementTokenProtected = "protected-new-token"
        };

        var replacementToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash = "new-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        context.RefreshTokens.AddRange(oldToken, replacementToken);
        await context.SaveChangesAsync();

        var userManager = CreateUserManager();

        userManager.Setup(x => x.FindByIdAsync("1"))
            .ReturnsAsync(user);

        userManager.Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Patient" });

        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();

        refreshService.Setup(x => x.HashToken("old-token"))
            .Returns("old-hash");

        refreshService.Setup(x => x.UnprotectToken("protected-new-token"))
            .Returns("new-token");

        refreshService.Setup(x => x.HashToken("new-token"))
            .Returns("new-hash");

        var jwtService = new Mock<IJwtTokenService>();

        jwtService.Setup(x => x.GenerateAccessToken(
                user.Id,
                user.Email!,
                It.IsAny<IList<string>>()))
            .Returns("grace-access-token");

        var familyLock = new Mock<IRefreshTokenFamilyLock>();

        familyLock.Setup(x => x.AcquireAsync(familyId))
            .Returns(Task.CompletedTask);

        var service = new AuthenticationService(
            userManager.Object,
            jwtService.Object,
            refreshService.Object,
            familyLock.Object,
            Options.Create(new JwtOptions
            {
                AccessTokenExpirationMinutes = 15,
                RefreshTokenExpirationDays = 7,
                RefreshTokenGracePeriodSeconds = 30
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
        Assert.Equal("grace-access-token", result.AccessToken);
        Assert.Equal("new-token", result.RefreshToken);
        Assert.Contains("Patient", result.Roles);

        var storedOldToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "old-hash");

        var storedReplacement = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "new-hash");

        Assert.NotNull(storedOldToken.RevokedAt);
        Assert.Equal(
            "protected-new-token",
            storedOldToken.ReplacementTokenProtected);

        Assert.Null(storedReplacement.RevokedAt);
        Assert.Equal(familyId, storedReplacement.FamilyId);

        Assert.Equal(2, await context.RefreshTokens.CountAsync());

        refreshService.Verify(
            x => x.GenerateRefreshToken(),
            Times.Never);

        refreshService.Verify(
            x => x.ProtectToken(It.IsAny<string>()),
            Times.Never);

        refreshService.Verify(
            x => x.UnprotectToken("protected-new-token"),
            Times.Once);

        familyLock.Verify(
            x => x.AcquireAsync(familyId),
            Times.Once);
    }

    [Fact]
    public async Task RefreshTokenAsync_ShouldRevokeActiveFamilyTokens_WhenOldTokenIsReusedAfterGracePeriod()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var dbOptions = new DbContextOptionsBuilder<ShifaDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new ShifaDbContext(dbOptions);
        await context.Database.EnsureCreatedAsync();

        var user = new ApplicationUser
        {
            Id = 1,
            UserName = "expired.grace.test",
            NormalizedUserName = "EXPIRED.GRACE.TEST",
            Email = "expired.grace@shifa.test",
            NormalizedEmail = "EXPIRED.GRACE@SHIFA.TEST",
            FirstName = "Expired",
            LastName = "Grace",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var familyId = Guid.NewGuid();
        var unrelatedFamilyId = Guid.NewGuid();

        var oldToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash = "expired-old-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            RevokedAt = DateTime.UtcNow.AddSeconds(-60),
            ReplacementTokenProtected = "protected-replacement"
        };

        var replacementToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash = "active-replacement-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        var anotherFamilyToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = unrelatedFamilyId,
            TokenHash = "unrelated-family-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        context.RefreshTokens.AddRange(
            oldToken,
            replacementToken,
            anotherFamilyToken);

        await context.SaveChangesAsync();

        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();

        refreshService.Setup(x => x.HashToken("reused-old-token"))
            .Returns("expired-old-hash");

        var familyLock = new Mock<IRefreshTokenFamilyLock>();

        familyLock.Setup(x => x.AcquireAsync(familyId))
            .Returns(Task.CompletedTask);

        var jwtService = new Mock<IJwtTokenService>();

        var service = new AuthenticationService(
            userManager.Object,
            jwtService.Object,
            refreshService.Object,
            familyLock.Object,
            Options.Create(new JwtOptions
            {
                AccessTokenExpirationMinutes = 15,
                RefreshTokenExpirationDays = 7,
                RefreshTokenGracePeriodSeconds = 30
            }),
            context,
            signInManager.Object);

        var result = await service.RefreshTokenAsync(
            new RefreshTokenRequest
            {
                RefreshToken = "reused-old-token"
            });

        Assert.Null(result);

        var storedOldToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "expired-old-hash");

        var storedReplacement = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "active-replacement-hash");

        var storedUnrelatedToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "unrelated-family-hash");

        Assert.NotNull(storedOldToken.RevokedAt);
        Assert.NotNull(storedReplacement.RevokedAt);

        Assert.Null(storedUnrelatedToken.RevokedAt);

        Assert.Equal(3, await context.RefreshTokens.CountAsync());

        userManager.Verify(
            x => x.FindByIdAsync(It.IsAny<string>()),
            Times.Never);

        refreshService.Verify(
            x => x.UnprotectToken(It.IsAny<string>()),
            Times.Never);

        refreshService.Verify(
            x => x.GenerateRefreshToken(),
            Times.Never);

        jwtService.Verify(
            x => x.GenerateAccessToken(
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<IList<string>>()),
            Times.Never);

        familyLock.Verify(
            x => x.AcquireAsync(familyId),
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
