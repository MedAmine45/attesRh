namespace ATTESTRH.Core.Entities;

public class AttestationHistory
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int AttestationTemplateId { get; set; }
    public AttestationTemplate AttestationTemplate { get; set; } = null!;

    public int? GeneratedByUserId { get; set; } // Null si généré par le collaborateur lui-même
    public User? GeneratedByUser { get; set; }

    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
}
