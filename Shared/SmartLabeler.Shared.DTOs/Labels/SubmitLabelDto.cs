namespace SmartLabeler.Shared.DTOs.Labels;

public class SubmitLabelDto
{
    public int ImageId { get; set; }
    public string Annotation { get; set; } = string.Empty;
    public string? Metadata { get; set; }
}
