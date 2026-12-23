
using HelpDesk.Application.DTOs.Sla;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.Services;

public class SlaPolicyService : ISlaPolicyService
{
    private readonly ISlaPolicyRepository _repository;

    public SlaPolicyService(ISlaPolicyRepository repository)
    {
        _repository = repository;
    }

    public async Task<SlaPolicyResponse> CreateAsync(
        CreateSlaPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name?.Trim();

        ValidatePolicy(
            name,
            request.Description,
            request.Priority,
            request.ResponseTimeMinutes,
            request.ResolutionTimeMinutes);

        if (await _repository.ExistsByNameAsync(name!, cancellationToken: cancellationToken))
            throw new ArgumentException("SLA policy already exists.");

        var policy = new SlaPolicy
        {
            Name = name!,
            Description = request.Description?.Trim(),
            Priority = request.Priority,
            ResponseTimeMinutes = request.ResponseTimeMinutes,
            ResolutionTimeMinutes = request.ResolutionTimeMinutes
        };

        await _repository.AddAsync(policy, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(policy);
    }

    public async Task<IReadOnlyList<SlaPolicyResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var policies = await _repository.GetAllAsync(cancellationToken);

        return policies.Select(MapToResponse).ToList();
    }

    public async Task<SlaPolicyResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid SLA policy ID.");

        var policy = await _repository.GetByIdAsync(id, cancellationToken);

        return policy == null ? null : MapToResponse(policy);
    }

    public async Task<SlaPolicyResponse> UpdateAsync(
        Guid id,
        UpdateSlaPolicyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid SLA policy ID.");

        var policy = await _repository.GetByIdAsync(id, cancellationToken);

        if (policy == null)
            throw new KeyNotFoundException("SLA policy not found.");

        var name = request.Name?.Trim();

        ValidatePolicy(
            name,
            request.Description,
            request.Priority,
            request.ResponseTimeMinutes,
            request.ResolutionTimeMinutes);

        if (await _repository.ExistsByNameAsync(
            name!,
            id,
            cancellationToken))
            throw new ArgumentException("Another SLA policy already uses this name.");

        policy.Name = name!;
        policy.Description = request.Description?.Trim();
        policy.Priority = request.Priority;
        policy.ResponseTimeMinutes = request.ResponseTimeMinutes;
        policy.ResolutionTimeMinutes = request.ResolutionTimeMinutes;
        policy.IsActive = request.IsActive;
        policy.UpdatedAt = DateTime.UtcNow;

        _repository.Update(policy);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(policy);
    }

    public async Task DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid SLA policy ID.");

        var policy = await _repository.GetByIdAsync(id, cancellationToken);

        if (policy == null)
            throw new KeyNotFoundException("SLA policy not found.");

        if (!policy.IsActive)
            throw new ArgumentException("SLA policy is already inactive.");

        policy.IsActive = false;
        policy.UpdatedAt = DateTime.UtcNow;

        _repository.Update(policy);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private static void ValidatePolicy(
        string? name,
        string? description,
        TicketPriority priority,
        int responseTimeMinutes,
        int resolutionTimeMinutes)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("SLA policy name is required.");

        if (name.Length > 150)
            throw new ArgumentException("SLA policy name cannot exceed 150 characters.");

        if (description?.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        if (!Enum.IsDefined(typeof(TicketPriority), priority))
            throw new ArgumentException("Invalid ticket priority.");

        if (responseTimeMinutes <= 0)
            throw new ArgumentException("Response time must be greater than zero.");

        if (resolutionTimeMinutes <= 0)
            throw new ArgumentException("Resolution time must be greater than zero.");

        if (responseTimeMinutes > resolutionTimeMinutes)
            throw new ArgumentException(
                "Response time cannot exceed resolution time.");
    }

    private static SlaPolicyResponse MapToResponse(SlaPolicy policy)
    {
        return new SlaPolicyResponse
        {
            Id = policy.Id,
            Name = policy.Name,
            Description = policy.Description,
            Priority = policy.Priority,
            ResponseTimeMinutes = policy.ResponseTimeMinutes,
            ResolutionTimeMinutes = policy.ResolutionTimeMinutes,
            IsActive = policy.IsActive,
            CreatedAt = policy.CreatedAt
        };
    }
}
