using HelpDesk.Application.DTOs.AuditLogs;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface IAuditLogRepository
{
    Task<AuditLog> CreateAsync(AuditLog auditLog);

    Task<AuditLog?> GetByIdAsync(Guid id);

    Task<List<AuditLog>> GetAllAsync(AuditLogFilterRequest filter);
}