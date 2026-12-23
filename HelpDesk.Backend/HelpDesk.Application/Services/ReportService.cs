using System.Text;
using HelpDesk.Application.DTOs.Reports;
using HelpDesk.Application.Interfaces;

namespace HelpDesk.Application.Services;

public class ReportService : IReportService
{
    private readonly ITicketReportRepository _repository;

    public ReportService(ITicketReportRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TicketReportRowResponse>> GetTicketsAsync(
        TicketReportFilterRequest filter)
    {
        ValidateFilter(filter);

        return await _repository.GetTicketsAsync(filter);
    }

    public async Task<byte[]> ExportTicketsCsvAsync(
        TicketReportFilterRequest filter)
    {
        ValidateFilter(filter);

        var tickets = await _repository.GetTicketsAsync(filter);

        var csv = new StringBuilder();

        csv.AppendLine(
            "Ticket Number,Title,Status,Priority,Department,Created By,Assigned To,Created At");

        foreach (var ticket in tickets)
        {
            csv.AppendLine(string.Join(",",
                EscapeCsv(ticket.TicketNumber),
                EscapeCsv(ticket.Title),
                EscapeCsv(ticket.Status),
                EscapeCsv(ticket.Priority),
                EscapeCsv(ticket.DepartmentName),
                EscapeCsv(ticket.CreatedByName),
                EscapeCsv(ticket.AssignedToName ?? string.Empty),
                EscapeCsv(ticket.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"))));
        }

        return Encoding.UTF8.GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(csv.ToString()))
            .ToArray();
    }

    private static void ValidateFilter(TicketReportFilterRequest filter)
    {
        if (filter.FromDate.HasValue &&
            filter.ToDate.HasValue &&
            filter.FromDate.Value.Date > filter.ToDate.Value.Date)
        {
            throw new ArgumentException(
                "FromDate cannot be greater than ToDate.");
        }
    }

    private static string EscapeCsv(string value)
    {
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}