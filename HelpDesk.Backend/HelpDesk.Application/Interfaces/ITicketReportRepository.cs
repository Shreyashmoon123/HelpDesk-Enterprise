using HelpDesk.Application.DTOs.Reports;

namespace HelpDesk.Application.Interfaces;

public interface ITicketReportRepository
{
    Task<List<TicketReportRowResponse>> GetTicketsAsync(
        TicketReportFilterRequest filter);
}