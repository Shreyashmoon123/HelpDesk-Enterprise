using FluentValidation;
using HelpDesk.Application.DTOs.SystemSettings;

namespace HelpDesk.Application.Validators.SystemSettings;

public class UpdateSystemSettingRequestValidator
    : AbstractValidator<UpdateSystemSettingRequest>
{
    public UpdateSystemSettingRequestValidator()
    {
        RuleFor(x => x.Value)
            .NotEmpty()
            .WithMessage("Setting value is required.")
            .MaximumLength(2000);

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required.")
            .MaximumLength(500);
    }
}