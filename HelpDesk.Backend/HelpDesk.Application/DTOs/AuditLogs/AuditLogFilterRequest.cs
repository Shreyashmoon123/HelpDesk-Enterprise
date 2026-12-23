namespace HelpDesk.Application.DTOs.AuditLogs;

public class AuditLogFilterRequest
{
    public Guid? UserId { get; set; }
    public string? Action { get; set; }
    public string? EntityName { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}