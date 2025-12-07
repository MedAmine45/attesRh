namespace ATTESTRH.Core.Entities;

public class AttestationTemplate
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty; // EMPLOYEUR, LIEU_TRAVAIL, MUTUELLE, ORIAS, etc.
    public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TemplatePath { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<AttestationHistory> AttestationHistories { get; set; } = new List<AttestationHistory>();
}
