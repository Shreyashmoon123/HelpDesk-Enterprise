using HelpDesk.Application.DTOs.AuditLogs;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repository;

    public AuditLogService(IAuditLogRepository repository)
    {
        _repository = repository;
    }

    public async Task<AuditLogResponse> CreateAsync(
        CreateAuditLogRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Action))
            throw new ArgumentException("Action is required.");

        if (string.IsNullOrWhiteSpace(request.EntityName))
            throw new ArgumentException("EntityName is required.");

        if (string.IsNullOrWhiteSpace(request.UserName))
            throw new ArgumentException("UserName is required.");

        if (request.Action.Length > 100)
            throw new ArgumentException("Action cannot exceed 100 characters.");

        if (request.EntityName.Length > 150)
            throw new ArgumentException("EntityName cannot exceed 150 characters.");

        var auditLog = new AuditLog
        {
            UserId = request.UserId,
            UserName = request.UserName.Trim(),
            Action = request.Action.Trim(),
            EntityName = request.EntityName.Trim(),
            EntityId = request.EntityId,
            Details = request.Details,
            IpAddress = request.IpAddress
        };

        var created = await _repository.CreateAsync(auditLog);

        return MapResponse(created);
    }

    public async Task<AuditLogResponse?> GetByIdAsync(Guid id)
    {
        var auditLog = await _repository.GetByIdAsync(id);

        return auditLog == null ? null : MapResponse(auditLog);
    }

    public async Task<List<AuditLogResponse>> GetAllAsync(
        AuditLogFilterRequest filter)
    {
        if (filter.FromDate.HasValue &&
            filter.ToDate.HasValue &&
            filter.FromDate.Value.Date > filter.ToDate.Value.Date)
        {
            throw new ArgumentException(
                "FromDate cannot be greater than ToDate.");
        }

        var logs = await _repository.GetAllAsync(filter);

        return logs.Select(MapResponse).ToList();
    }

    private static AuditLogResponse MapResponse(AuditLog auditLog)
    {
        return new AuditLogResponse
        {
            Id = auditLog.Id,
            UserId = auditLog.UserId,
            UserName = auditLog.UserName,
            Action = auditLog.Action,
            EntityName = auditLog.EntityName,
            EntityId = auditLog.EntityId,
            Details = auditLog.Details,
            IpAddress = auditLog.IpAddress,
            CreatedAt = auditLog.CreatedAt
        };
    }
}