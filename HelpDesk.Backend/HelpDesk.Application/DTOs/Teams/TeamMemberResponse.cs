namespace HelpDesk.Application.DTOs.Teams;

public class TeamMemberResponse
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsTeamLead { get; set; }
    public DateTime JoinedAt { get; set; }
}