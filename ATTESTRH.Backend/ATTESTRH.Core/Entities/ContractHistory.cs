namespace ATTESTRH.Core.Entities;

public class ContractHistory
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string TypeContrat { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string Poste { get; set; } = string.Empty;
    public string UO { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
