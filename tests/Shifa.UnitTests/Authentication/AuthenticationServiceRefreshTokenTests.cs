using Microsoft.AspNetCore.Identity;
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

public class AuthenticationServiceRefreshTokenTests
{
    [Fact]
    public async Task RefreshTokenAsync_ShouldReturnNull_WhenTokenDoesNotExist()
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

        var request = new RefreshTokenRequest
        {
            RefreshToken = "unknown-token"
        };

        var result = await service.RefreshTokenAsync(request);

        Assert.Null(result);

        userManager.Verify(
            x => x.FindByIdAsync(It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task RefreshTokenAsync_ShouldReturnNull_WhenTokenIsExpired()
    {
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);

        var refreshService = new Mock<IRefreshTokenService>();
        refreshService
            .Setup(x => x.HashToken("expired-token"))
            .Returns("expired-hash");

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

        context.RefreshTokens.Add(new RefreshToken
        {
            UserId = 1,
            TokenHash = "expired-hash",
            ExpiresAt = DateTime.UtcNow.AddMinutes(-10)
        });

        await context.SaveChangesAsync();

        var familyLock = new Mock<IRefreshTokenFamilyLock>();

        var service = new AuthenticationService(
            userManager.Object,
            jwtService.Object,
            refreshService.Object,
            familyLock.Object,
            options,
            context,
            signInManager.Object);

        var request = new RefreshTokenRequest
        {
            RefreshToken = "expired-token"
        };

        var result = await service.RefreshTokenAsync(request);

        Assert.Null(result);

        userManager.Verify(
            x => x.FindByIdAsync(It.IsAny<string>()),
            Times.Never);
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