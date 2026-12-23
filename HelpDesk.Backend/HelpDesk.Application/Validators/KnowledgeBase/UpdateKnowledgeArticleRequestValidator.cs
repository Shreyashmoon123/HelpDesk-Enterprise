using FluentValidation;
using HelpDesk.Application.DTOs.KnowledgeBase;

namespace HelpDesk.Application.Validators.KnowledgeBase;

public class UpdateKnowledgeArticleRequestValidator
    : AbstractValidator<UpdateKnowledgeArticleRequest>
{
    public UpdateKnowledgeArticleRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200);

        RuleFor(x => x.Summary)
            .NotEmpty()
            .WithMessage("Summary is required.")
            .MaximumLength(500);

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Content is required.")
            .MaximumLength(20000);

        RuleFor(x => x.Category)
            .NotEmpty()
            .WithMessage("Category is required.")
            .MaximumLength(100);

        RuleFor(x => x.Tags)
            .MaximumLength(500);
    }
}