using AiDevPlatform.Application.DTOs.Projects;
using FluentValidation;

namespace AiDevPlatform.Application.Validators;

public class CreateProjectDtoValidator : AbstractValidator<CreateProjectDto>
{
    public CreateProjectDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.GitHubUrl)
            .Must(url => url == null || Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("GitHub URL must be a valid URL.");
    }
}
