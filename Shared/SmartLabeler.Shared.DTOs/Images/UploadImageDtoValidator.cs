using FluentValidation;

namespace SmartLabeler.Shared.DTOs.Images;

public class UploadImageDtoValidator : AbstractValidator<UploadImageDto>
{
    private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxFileSize = 10 * 1024 * 1024; // 10MB

    public UploadImageDtoValidator()
    {
        RuleFor(x => x.Files)
            .NotEmpty().WithMessage("Please select at least one image to upload.");

        RuleForEach(x => x.Files).ChildRules(file =>
        {
            file.RuleFor(f => f.Length)
                .ExclusiveBetween(0, MaxFileSize)
                .WithMessage(f => $"File {f.FileName} exceeds the maximum allowed size of 10MB.");

            file.RuleFor(f => Path.GetExtension(f.FileName).ToLower())
                .Must(ext => _allowedExtensions.Contains(ext))
                .WithMessage(f => $"File {f.FileName} has an invalid extension. Allowed extensions are: {string.Join(", ", _allowedExtensions)}");
        });
    }
}
