using HelpDesk.Application.DTOs.Reports;

namespace HelpDesk.Application.Interfaces;

public interface IReportService
{
    Task<List<TicketReportRowResponse>> GetTicketsAsync(
        TicketReportFilterRequest filter);

    Task<byte[]> ExportTicketsCsvAsync(
        TicketReportFilterRequest filter);
}