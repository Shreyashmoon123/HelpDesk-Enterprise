using System.Net.Mail;
using HelpDesk.Application.DTOs.Users;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName))
            throw new ArgumentException("First name is required.");

        if (string.IsNullOrWhiteSpace(request.LastName))
            throw new ArgumentException("Last name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email is required.");

        if (request.Email.Trim().Length > 256 ||
            !MailAddress.TryCreate(request.Email.Trim(), out _))
            throw new ArgumentException("A valid email address is required.");

        if (string.IsNullOrWhiteSpace(request.Password) ||
            request.Password.Length < 8)
            throw new ArgumentException("Password must contain at least 8 characters.");

        if (request.DepartmentId == Guid.Empty)
            throw new ArgumentException("DepartmentId is required.");

        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.GetByEmailAsync(email, cancellationToken) is not null)
            throw new ArgumentException("A user with this email already exists.");

        if (!await _userRepository.DepartmentExistsAsync(
                request.DepartmentId,
                cancellationToken))
            throw new ArgumentException("Department not found.");

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            DepartmentId = request.DepartmentId
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(user);
    }

    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);

        return users.Select(MapToResponse).ToList();
    }

    public async Task<UserResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);

        return user is null ? null : MapToResponse(user);
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            IsActive = user.IsActive,
            DepartmentId = user.DepartmentId,
            CreatedAt = user.CreatedAt
        };
    }
}