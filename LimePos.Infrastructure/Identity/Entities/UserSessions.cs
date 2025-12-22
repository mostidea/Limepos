using LimePos.Domain.Entities;

public class UserSession : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid CompanyId { get; set; }

    public string SessionToken { get; set; } = null!;
    public string DeviceName { get; set; } = null!;
    public string IpAddress { get; set; } = null!;

    public DateTime LoginAt { get; set; }
    public DateTime? LogoutAt { get; set; }

    public bool IsActive { get; set; }
}
