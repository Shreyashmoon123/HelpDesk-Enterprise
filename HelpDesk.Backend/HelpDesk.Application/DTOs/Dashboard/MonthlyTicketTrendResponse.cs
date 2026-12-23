namespace HelpDesk.Application.DTOs.Dashboard;

public class MonthlyTicketTrendResponse
{
    public string Month { get; set; } = string.Empty;
    public int Year { get; set; }
    public int TicketCount { get; set; }
}