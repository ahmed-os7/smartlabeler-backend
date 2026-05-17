using SmartLabeler.Core.Domain.Common;

namespace SmartLabeler.Core.Domain.Entities;

public class PasswordResetOtp : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string OtpCode { get; set; } = string.Empty;
    public DateTime ExpirationTime { get; set; }
    public bool IsUsed { get; set; }
    public int FailedAttempts { get; set; }
}
