using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.DTOs.Reports;

public class TicketReportFilterRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public TicketStatus? Status { get; set; }
    public TicketPriority? Priority { get; set; }
    public Guid? DepartmentId { get; set; }
}