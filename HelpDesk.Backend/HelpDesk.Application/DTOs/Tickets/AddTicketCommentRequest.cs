namespace HelpDesk.Application.DTOs.Tickets;

public class AddTicketCommentRequest
{
    public string Content { get; set; } = string.Empty;

    public bool IsInternal { get; set; }
}