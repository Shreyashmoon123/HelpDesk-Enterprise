using HelpDesk.Application.DTOs.AuditLogs;

namespace HelpDesk.Application.Interfaces;

public interface IAuditLogService
{
    Task<AuditLogResponse> CreateAsync(CreateAuditLogRequest request);

    Task<AuditLogResponse?> GetByIdAsync(Guid id);

    Task<List<AuditLogResponse>> GetAllAsync(
        AuditLogFilterRequest filter);
}