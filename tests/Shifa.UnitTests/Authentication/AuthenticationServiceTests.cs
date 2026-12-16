
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Shifa.Infrastructure.Authentication;
using Shifa.Infrastructure.Identity;
using Shifa.Infrastructure.Persistence;
using Shifa.Application.Interfaces.Authentication;
using Shifa.Application.DTOs.Authentication;

namespace Shifa.UnitTests.Authentication;

public class AuthenticationServiceTests
{
    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        var userManager = CreateUserManager();

        userManager
            .Setup(x => x.FindByEmailAsync("missing@test.com"))
            .ReturnsAsync((ApplicationUser?)null);

        var signInManager = CreateSignInManager(userManager.Object);

        var service = CreateService(
            userManager.Object,
            signInManager.Object,
            new ShifaDbContext(
                new DbContextOptionsBuilder<ShifaDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options));

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = "missing@test.com",
            Password = "Password123"
        });

        Assert.Null(result);

        signInManager.Verify(
            x => x.CheckPasswordSignInAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenUserIsInactive()
    {
        var user = CreateUser(isActive: false);
        var userManager = CreateUserManager();

        userManager
            .Setup(x => x.FindByEmailAsync(user.Email!))
            .ReturnsAsync(user);

        var signInManager = CreateSignInManager(userManager.Object);

        var service = CreateService(
            userManager.Object,
            signInManager.Object,
            new ShifaDbContext(
                new DbContextOptionsBuilder<ShifaDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options));

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = user.Email!,
            Password = "Password123"
        });

        Assert.Null(result);

        signInManager.Verify(
            x => x.CheckPasswordSignInAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>(),
                It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenPasswordIsIncorrect()
    {
        var user = CreateUser();
        var userManager = CreateUserManager();

        userManager
            .Setup(x => x.FindByEmailAsync(user.Email!))
            .ReturnsAsync(user);

        var signInManager = CreateSignInManager(userManager.Object);

        signInManager
            .Setup(x => x.CheckPasswordSignInAsync(
                user,
                "WrongPassword",
                true))
            .ReturnsAsync(SignInResult.Failed);

        var service = CreateService(
            userManager.Object,
            signInManager.Object,
            new ShifaDbContext(
                new DbContextOptionsBuilder<ShifaDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options));

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = user.Email!,
            Password = "WrongPassword"
        });

        Assert.Null(result);

        signInManager.Verify(
            x => x.CheckPasswordSignInAsync(
                user,
                "WrongPassword",
                true),
            Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ShouldThrowUnauthorizedAccessException_WhenAccountIsLockedOut()
    {
        var user = CreateUser();
        var userManager = CreateUserManager();

        userManager
            .Setup(x => x.FindByEmailAsync(user.Email!))
            .ReturnsAsync(user);

        var lockoutEnd = DateTimeOffset.UtcNow.AddMinutes(10);

        userManager
            .Setup(x => x.GetLockoutEndDateAsync(user))
            .ReturnsAsync(lockoutEnd);

        var signInManager = CreateSignInManager(userManager.Object);

        signInManager
            .Setup(x => x.CheckPasswordSignInAsync(
                user,
                "Password123",
                true))
            .ReturnsAsync(SignInResult.LockedOut);

        var service = CreateService(
            userManager.Object,
            signInManager.Object,
            new ShifaDbContext(
                new DbContextOptionsBuilder<ShifaDbContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options));

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.LoginAsync(new LoginRequest
            {
                Email = user.Email!,
                Password = "Password123"
            }));

        Assert.Contains("temporarily locked", exception.Message);

        userManager.Verify(
            x => x.GetLockoutEndDateAsync(user),
            Times.Once);
    }

    [Fact]
    public async Task LoginAsync_ShouldCreateRefreshTokenAndReturnAuthenticationResponse_WhenCredentialsAreValid()
    {
        var user = CreateUser();

        var userManager = CreateUserManager();

        userManager
            .Setup(x => x.FindByEmailAsync(user.Email!))
            .ReturnsAsync(user);

        userManager
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Patient" });

        var signInManager = CreateSignInManager(userManager.Object);

        signInManager
            .Setup(x => x.CheckPasswordSignInAsync(
                user,
                "Password123",
                true))
            .ReturnsAsync(SignInResult.Success);

        var jwtService = new Mock<IJwtTokenService>();

        jwtService
            .Setup(x => x.GenerateAccessToken(
                user.Id,
                user.Email!,
                It.IsAny<IList<string>>()))
            .Returns("access-token");

        var refreshService = new Mock<IRefreshTokenService>();

        refreshService
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh-token");

        refreshService
            .Setup(x => x.HashToken("refresh-token"))
            .Returns("hashed-refresh-token");

        var dbOptions = new DbContextOptionsBuilder<ShifaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ShifaDbContext(dbOptions);

        var familyLock = new Mock<IRefreshTokenFamilyLock>();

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

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = user.Email!,
            Password = "Password123"
        });

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.UserId);
        Assert.Equal(user.Email, result.Email);
        Assert.Equal("access-token", result.AccessToken);
        Assert.Equal("refresh-token", result.RefreshToken);
        Assert.Contains("Patient", result.Roles);

        var storedToken = await context.RefreshTokens.SingleAsync();

        Assert.Equal(user.Id, storedToken.UserId);
        Assert.Equal("hashed-refresh-token", storedToken.TokenHash);
        Assert.True(storedToken.ExpiresAt > DateTime.UtcNow);
        Assert.NotEqual(Guid.Empty, storedToken.FamilyId);

        jwtService.Verify(
            x => x.GenerateAccessToken(
                user.Id,
                user.Email!,
                It.IsAny<IList<string>>()),
            Times.Once);

        refreshService.Verify(
            x => x.GenerateRefreshToken(),
            Times.Once);
    }

    private static ApplicationUser CreateUser(bool isActive = true)
    {
        return new ApplicationUser
        {
            Id = 1,
            Email = "test@shifa.com",
            UserName = "test@shifa.com",
            FirstName = "Test",
            LastName = "User",
            IsActive = isActive
        };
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

    private static AuthenticationService CreateService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ShifaDbContext context)
    {
        return new AuthenticationService(
            userManager,
            Mock.Of<IJwtTokenService>(),
            Mock.Of<IRefreshTokenService>(),
            Mock.Of<IRefreshTokenFamilyLock>(),
            Options.Create(new JwtOptions()),
            context,
            signInManager);
    }
}
