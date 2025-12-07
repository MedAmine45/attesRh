namespace ATTESTRH.Core.Entities;

public class AccessLog
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime AccessDate { get; set; } = DateTime.UtcNow;
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty; // LOGIN, GENERATE_ATTESTATION, etc.
}
