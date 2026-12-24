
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


    [Fact]
    public async Task RefreshTokenAsync_ShouldRevokeActiveFamilyTokens_WhenReplacementTokenIsMissingWithinGracePeriod()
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
            UserName = "missing.replacement.test",
            NormalizedUserName = "MISSING.REPLACEMENT.TEST",
            Email = "missing.replacement@shifa.test",
            NormalizedEmail = "MISSING.REPLACEMENT@SHIFA.TEST",
            FirstName = "Missing",
            LastName = "Replacement",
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
            TokenHash = "missing-old-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            RevokedAt = DateTime.UtcNow.AddSeconds(-5),
            ReplacementTokenProtected = null
        };

        var activeFamilyToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash = "missing-active-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        var unrelatedToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = unrelatedFamilyId,
            TokenHash = "missing-unrelated-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        context.RefreshTokens.AddRange(
            oldToken,
            activeFamilyToken,
            unrelatedToken);

        await context.SaveChangesAsync();

        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();

        refreshService.Setup(x => x.HashToken("missing-old-token"))
            .Returns("missing-old-hash");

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
                RefreshToken = "missing-old-token"
            });

        Assert.Null(result);

        var storedOldToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "missing-old-hash");

        var storedActiveToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "missing-active-hash");

        var storedUnrelatedToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "missing-unrelated-hash");

        Assert.NotNull(storedOldToken.RevokedAt);
        Assert.Null(storedOldToken.ReplacementTokenProtected);

        Assert.NotNull(storedActiveToken.RevokedAt);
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


    [Fact]
    public async Task RefreshTokenAsync_ShouldRevokeActiveFamilyTokens_WhenReplacementTokenCannotBeUnprotectedWithinGracePeriod()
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
            UserName = "unprotect.failure.test",
            NormalizedUserName = "UNPROTECT.FAILURE.TEST",
            Email = "unprotect.failure@shifa.test",
            NormalizedEmail = "UNPROTECT.FAILURE@SHIFA.TEST",
            FirstName = "Unprotect",
            LastName = "Failure",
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
            TokenHash = "unprotect-old-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            RevokedAt = DateTime.UtcNow.AddSeconds(-5),
            ReplacementTokenProtected = "invalid-protected-token"
        };

        var activeFamilyToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash = "unprotect-active-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        var unrelatedToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = unrelatedFamilyId,
            TokenHash = "unprotect-unrelated-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        context.RefreshTokens.AddRange(
            oldToken,
            activeFamilyToken,
            unrelatedToken);

        await context.SaveChangesAsync();

        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();

        refreshService.Setup(x => x.HashToken("unprotect-old-token"))
            .Returns("unprotect-old-hash");

        refreshService.Setup(x => x.UnprotectToken("invalid-protected-token"))
            .Returns((string?)null);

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
                RefreshToken = "unprotect-old-token"
            });

        Assert.Null(result);

        var storedOldToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "unprotect-old-hash");

        var storedActiveToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "unprotect-active-hash");

        var storedUnrelatedToken = await context.RefreshTokens
            .AsNoTracking()
            .SingleAsync(x => x.TokenHash == "unprotect-unrelated-hash");

        Assert.NotNull(storedOldToken.RevokedAt);
        Assert.Equal(
            "invalid-protected-token",
            storedOldToken.ReplacementTokenProtected);

        Assert.NotNull(storedActiveToken.RevokedAt);
        Assert.Null(storedUnrelatedToken.RevokedAt);

        Assert.Equal(3, await context.RefreshTokens.CountAsync());

        userManager.Verify(
            x => x.FindByIdAsync(It.IsAny<string>()),
            Times.Never);

        refreshService.Verify(
            x => x.UnprotectToken("invalid-protected-token"),
            Times.Once);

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

    [Fact]
    public async Task RefreshTokenAsync_ShouldReturnNull_WhenUserDoesNotExistDuringGracePeriod()
    {
        var dbOptions = new DbContextOptionsBuilder<ShifaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings =>
                warnings.Ignore(
                    Microsoft.EntityFrameworkCore.Diagnostics
                        .InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        await using var context = new ShifaDbContext(dbOptions);

        var familyId = Guid.NewGuid();

        var oldToken = new RefreshToken
        {
            UserId = 999,
            FamilyId = familyId,
            TokenHash = "missing-user-old-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            RevokedAt = DateTime.UtcNow.AddSeconds(-5),
            ReplacementTokenProtected = "protected-replacement"
        };

        var replacementToken = new RefreshToken
        {
            UserId = 999,
            FamilyId = familyId,
            TokenHash = "missing-user-replacement-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        context.RefreshTokens.AddRange(oldToken, replacementToken);
        await context.SaveChangesAsync();

        var userManager = CreateUserManager();

        userManager.Setup(x => x.FindByIdAsync("999"))
            .ReturnsAsync((ApplicationUser?)null);

        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();

        refreshService.Setup(x => x.HashToken("missing-user-old-token"))
            .Returns("missing-user-old-hash");

        refreshService.Setup(x => x.UnprotectToken("protected-replacement"))
            .Returns("replacement-token");

        refreshService.Setup(x => x.HashToken("replacement-token"))
            .Returns("missing-user-replacement-hash");

        var jwtService = new Mock<IJwtTokenService>();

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
                RefreshToken = "missing-user-old-token"
            });

        Assert.Null(result);

        var storedOldToken = await context.RefreshTokens
            .SingleAsync(x => x.TokenHash == "missing-user-old-hash");

        var storedReplacement = await context.RefreshTokens
            .SingleAsync(x => x.TokenHash == "missing-user-replacement-hash");

        Assert.NotNull(storedOldToken.RevokedAt);
        Assert.Null(storedReplacement.RevokedAt);

        Assert.Equal(2, await context.RefreshTokens.CountAsync());

        userManager.Verify(
            x => x.FindByIdAsync("999"),
            Times.Once);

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


    [Fact]
    public async Task RefreshTokenAsync_ShouldReturnNull_WhenUserIsInactiveDuringGracePeriod()
    {
        var dbOptions = new DbContextOptionsBuilder<ShifaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings =>
                warnings.Ignore(
                    Microsoft.EntityFrameworkCore.Diagnostics
                        .InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        await using var context = new ShifaDbContext(dbOptions);

        var user = new ApplicationUser
        {
            Id = 1,
            UserName = "inactive.grace.test",
            NormalizedUserName = "INACTIVE.GRACE.TEST",
            Email = "inactive.grace@shifa.test",
            NormalizedEmail = "INACTIVE.GRACE@SHIFA.TEST",
            FirstName = "Inactive",
            LastName = "Grace",
            IsActive = false,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var familyId = Guid.NewGuid();

        var oldToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash = "inactive-old-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            RevokedAt = DateTime.UtcNow.AddSeconds(-5),
            ReplacementTokenProtected = "protected-inactive-replacement"
        };

        var replacementToken = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash = "inactive-replacement-hash",
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        context.RefreshTokens.AddRange(oldToken, replacementToken);
        await context.SaveChangesAsync();

        var userManager = CreateUserManager();

        userManager.Setup(x => x.FindByIdAsync("1"))
            .ReturnsAsync(user);

        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();

        refreshService.Setup(x => x.HashToken("inactive-old-token"))
            .Returns("inactive-old-hash");

        refreshService.Setup(
                x => x.UnprotectToken("protected-inactive-replacement"))
            .Returns("inactive-replacement-token");

        refreshService.Setup(x => x.HashToken("inactive-replacement-token"))
            .Returns("inactive-replacement-hash");

        var jwtService = new Mock<IJwtTokenService>();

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
                RefreshToken = "inactive-old-token"
            });

        Assert.Null(result);

        var storedOldToken = await context.RefreshTokens
            .SingleAsync(x => x.TokenHash == "inactive-old-hash");

        var storedReplacement = await context.RefreshTokens
            .SingleAsync(x => x.TokenHash == "inactive-replacement-hash");

        Assert.NotNull(storedOldToken.RevokedAt);
        Assert.Null(storedReplacement.RevokedAt);

        Assert.Equal(2, await context.RefreshTokens.CountAsync());

        userManager.Verify(
            x => x.FindByIdAsync("1"),
            Times.Once);

        userManager.Verify(
            x => x.GetRolesAsync(It.IsAny<ApplicationUser>()),
            Times.Never);

        jwtService.Verify(
            x => x.GenerateAccessToken(
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<IList<string>>()),
            Times.Never);

        refreshService.Verify(
            x => x.GenerateRefreshToken(),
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
