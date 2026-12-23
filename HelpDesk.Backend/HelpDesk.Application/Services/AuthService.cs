
using HelpDesk.Application.DTOs.Auth;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Application.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _repository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(
        IAuthRepository repository,
        ITokenService tokenService,
        IPasswordHasher<User> passwordHasher)
    {
        _repository = repository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Email and password are required.");

        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _repository.GetUserByEmailAsync(
            email, cancellationToken);

        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var verificationResult = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(
                user, request.Password);
        }

        return await CreateAuthResponseAsync(user, cancellationToken);
    }

    public async Task<AuthResponse> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new ArgumentException("Refresh token is required.");

        var tokenHash = _tokenService.HashToken(request.RefreshToken);

        var storedToken = await _repository.GetRefreshTokenAsync(
            tokenHash, cancellationToken);

        if (storedToken == null ||
            storedToken.RevokedAt.HasValue ||
            storedToken.ExpiresAt <= DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        if (!storedToken.User.IsActive)
            throw new UnauthorizedAccessException("User account is inactive.");

        storedToken.RevokedAt = DateTime.UtcNow;

        return await CreateAuthResponseAsync(
            storedToken.User, cancellationToken);
    }

    public async Task LogoutAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new ArgumentException("Refresh token is required.");

        var tokenHash = _tokenService.HashToken(request.RefreshToken);

        var storedToken = await _repository.GetRefreshTokenAsync(
            tokenHash, cancellationToken);

        if (storedToken == null || storedToken.RevokedAt.HasValue)
            return;

        storedToken.RevokedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync(cancellationToken);
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(
        User user,
        CancellationToken cancellationToken)
    {
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        var accessExpiry = _tokenService.GetAccessTokenExpiryUtc();
        var refreshExpiry = _tokenService.GetRefreshTokenExpiryUtc();

        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = _tokenService.HashToken(refreshToken),
            ExpiresAt = refreshExpiry
        };

        await _repository.AddRefreshTokenAsync(
            refreshTokenEntity, cancellationToken);

        await _repository.SaveChangesAsync(cancellationToken);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessExpiry,
            RefreshTokenExpiresAt = refreshExpiry,
            UserId = user.Id,
            Email = user.Email,
            FullName = $"{user.FirstName} {user.LastName}"
        };
    }
}
