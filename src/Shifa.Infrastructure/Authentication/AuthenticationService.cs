using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Shifa.Application.DTOs.Authentication;
using Shifa.Application.Interfaces.Authentication;
using Shifa.Domain.Entities.Patients;
using Shifa.Infrastructure.Identity;
using Shifa.Infrastructure.Persistence;

namespace Shifa.Infrastructure.Authentication;

public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly JwtOptions _jwtOptions;
    private readonly ShifaDbContext _context;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private static readonly TimeSpan RefreshTokenReuseGracePeriod =
    TimeSpan.FromSeconds(30);

    public AuthenticationService(
        UserManager<ApplicationUser> userManager,
        IJwtTokenService jwtTokenService,
        IRefreshTokenService refreshTokenService,
        IOptions<JwtOptions> jwtOptions,
        ShifaDbContext context,
        SignInManager<ApplicationUser> signInManager
        )
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
        _refreshTokenService = refreshTokenService;
        _jwtOptions = jwtOptions.Value;
        _context = context;
        _signInManager = signInManager;
    }

    public async Task<AuthenticationResponse?> LoginAsync(
        LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return null;

        if (!user.IsActive)
            return null;

        var signInResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (signInResult.IsLockedOut)
        {
            var lockoutEnd = await _userManager.GetLockoutEndDateAsync(user);

            throw new UnauthorizedAccessException(
                $"Account is temporarily locked until {lockoutEnd:O}.");
        }

        if (!signInResult.Succeeded)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = _jwtTokenService.GenerateAccessToken(
            user.Id,
            user.Email!,
            roles);

        var refreshToken = _refreshTokenService.GenerateRefreshToken();


        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = Guid.NewGuid(),
            TokenHash = _refreshTokenService.HashToken(refreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(
                _jwtOptions.RefreshTokenExpirationDays)
        };


        _context.RefreshTokens.Add(refreshTokenEntity);
        await _context.SaveChangesAsync();

        return new AuthenticationResponse
        {
            UserId = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles,
            AccessToken = accessToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(
                _jwtOptions.AccessTokenExpirationMinutes),
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshTokenEntity.ExpiresAt
        };
    }


    public async Task<AuthenticationResponse> RegisterAsync(
        RegisterRequest request)
    {
        if (request.Password != request.ConfirmPassword)
            throw new ArgumentException("Passwords do not match.");

        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
            throw new InvalidOperationException("Email is already registered.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsActive = true
        };

        // Keep user, role, patient profile and refresh token in one transaction.
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var result = await _userManager.CreateAsync(
            user,
            request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(
                "; ",
                result.Errors.Select(error => error.Description));

            throw new InvalidOperationException(errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "Patient");

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                "; ",
                roleResult.Errors.Select(error => error.Description));

            throw new InvalidOperationException(errors);
        }

        // Create the patient's profile.
        _context.Patients.Add(new Patient
        {
            UserId = user.Id
        });

        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = _jwtTokenService.GenerateAccessToken(
            user.Id,
            user.Email!,
            roles);

        var refreshToken = _refreshTokenService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = Guid.NewGuid(),
            TokenHash = _refreshTokenService.HashToken(refreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(
                _jwtOptions.RefreshTokenExpirationDays)
        };

        _context.RefreshTokens.Add(refreshTokenEntity);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return new AuthenticationResponse
        {
            UserId = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles,
            AccessToken = accessToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(
                _jwtOptions.AccessTokenExpirationMinutes),
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshTokenEntity.ExpiresAt
        };
    }




    public async Task<AuthenticationResponse?> RefreshTokenAsync(
        RefreshTokenRequest request)
    {
        var tokenHash = _refreshTokenService.HashToken(request.RefreshToken);

        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        var now = DateTime.UtcNow;

        if (storedToken is null)
            return null;

        // Handle a repeated request during the grace period.
        if (storedToken.IsRevoked)
        {
            var gracePeriodEnd = storedToken.RevokedAt!.Value.AddSeconds(
                _jwtOptions.RefreshTokenGracePeriodSeconds);

            if (now > gracePeriodEnd ||
                string.IsNullOrEmpty(storedToken.ReplacementTokenProtected))
            {
                await _context.RefreshTokens
                    .Where(t =>
                        t.FamilyId == storedToken.FamilyId &&
                        t.RevokedAt == null)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(t => t.RevokedAt, now));

                return null;
            }

            var replacementToken = _refreshTokenService.UnprotectToken(
                storedToken.ReplacementTokenProtected);

            if (replacementToken is null)
                return null;

            var replacementHash = _refreshTokenService.HashToken(
                replacementToken);

            var replacementEntity = await _context.RefreshTokens
                .FirstOrDefaultAsync(t =>
                    t.TokenHash == replacementHash &&
                    t.FamilyId == storedToken.FamilyId &&
                    t.RevokedAt == null &&
                    t.ExpiresAt > now);

            if (replacementEntity is null)
                return null;

            var existingUser = await _userManager.FindByIdAsync(
                storedToken.UserId.ToString());

            if (existingUser is null || !existingUser.IsActive)
                return null;

            var existingRoles = await _userManager.GetRolesAsync(existingUser);

            var existingAccessToken = _jwtTokenService.GenerateAccessToken(
                existingUser.Id,
                existingUser.Email!,
                existingRoles);

            return new AuthenticationResponse
            {
                UserId = existingUser.Id,
                Email = existingUser.Email!,
                FirstName = existingUser.FirstName,
                LastName = existingUser.LastName,
                Roles = existingRoles,
                AccessToken = existingAccessToken,
                AccessTokenExpiresAt = now.AddMinutes(
                    _jwtOptions.AccessTokenExpirationMinutes),
                RefreshToken = replacementToken,
                RefreshTokenExpiresAt = replacementEntity.ExpiresAt
            };
        }

        if (storedToken.IsExpired)
            return null;

        var user = await _userManager.FindByIdAsync(
            storedToken.UserId.ToString());

        if (user is null || !user.IsActive)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = _jwtTokenService.GenerateAccessToken(
            user.Id,
            user.Email!,
            roles);

        var newRefreshToken = _refreshTokenService.GenerateRefreshToken();

        var newRefreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            FamilyId = storedToken.FamilyId,
            TokenHash = _refreshTokenService.HashToken(newRefreshToken),
            ExpiresAt = now.AddDays(
                _jwtOptions.RefreshTokenExpirationDays)
        };

        var protectedReplacementToken = _refreshTokenService.ProtectToken(
            newRefreshToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var affectedRows = await _context.RefreshTokens
            .Where(t =>
                t.Id == storedToken.Id &&
                t.RevokedAt == null &&
                t.ExpiresAt > now)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.RevokedAt, now)
                .SetProperty(
                    t => t.ReplacementTokenProtected,
                    protectedReplacementToken));

        if (affectedRows != 1)
        {
            await transaction.RollbackAsync();
            return null;
        }

        _context.RefreshTokens.Add(newRefreshTokenEntity);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return new AuthenticationResponse
        {
            UserId = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles,
            AccessToken = accessToken,
            AccessTokenExpiresAt = now.AddMinutes(
                _jwtOptions.AccessTokenExpirationMinutes),
            RefreshToken = newRefreshToken,
            RefreshTokenExpiresAt = newRefreshTokenEntity.ExpiresAt
        };
    }




    public async Task<bool> LogoutAsync(LogoutRequest request)
    {
        var tokenHash = _refreshTokenService.HashToken(
            request.RefreshToken);

        var now = DateTime.UtcNow;

        var affectedRows = await _context.RefreshTokens
            .Where(t =>
                t.TokenHash == tokenHash &&
                t.RevokedAt == null &&
                t.ExpiresAt > now)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.RevokedAt, now));

        return affectedRows == 1;
    }


}