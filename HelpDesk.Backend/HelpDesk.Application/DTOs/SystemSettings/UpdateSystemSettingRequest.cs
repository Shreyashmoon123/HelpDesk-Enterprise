namespace HelpDesk.Application.DTOs.SystemSettings;

public class UpdateSystemSettingRequest
{
    public string Value { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}