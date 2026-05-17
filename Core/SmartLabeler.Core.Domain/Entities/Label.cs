using SmartLabeler.Core.Domain.Common;

namespace SmartLabeler.Core.Domain.Entities;

public class Label : BaseEntity
{
    public string Annotation { get; set; } = string.Empty;
    public string? Metadata { get; set; } // JSON or extra info
    
    public int ImageId { get; set; }
    public Image? Image { get; set; }
    
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
}
