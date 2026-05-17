using FluentValidation;

namespace SmartLabeler.Shared.DTOs.Labels;

public class SubmitLabelDtoValidator : AbstractValidator<SubmitLabelDto>
{
    public SubmitLabelDtoValidator()
    {
        RuleFor(x => x.ImageId)
            .GreaterThan(0).WithMessage("Valid Image ID is required.");

        RuleFor(x => x.Annotation)
            .NotEmpty().WithMessage("Annotation cannot be empty.")
            .MaximumLength(1000).WithMessage("Annotation is too long.");
    }
}
