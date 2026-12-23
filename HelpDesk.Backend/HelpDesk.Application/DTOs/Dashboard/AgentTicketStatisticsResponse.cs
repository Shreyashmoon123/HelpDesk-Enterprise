namespace HelpDesk.Application.DTOs.Dashboard;

public class AgentTicketStatisticsResponse
{
    public Guid AgentId { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public int AssignedTicketCount { get; set; }
    public int InProgressTicketCount { get; set; }
    public int ResolvedTicketCount { get; set; }
}