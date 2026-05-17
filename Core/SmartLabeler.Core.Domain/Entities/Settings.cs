using SmartLabeler.Core.Domain.Common;

namespace SmartLabeler.Core.Domain.Entities;

public class Settings : BaseEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = "General"; // General, AI, System, UI
}
