namespace ATTESTRH.Core.Entities;

public class Formation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string Nom { get; set; } = string.Empty;
    public string Diplome { get; set; } = string.Empty;
    public DateTime DateObtention { get; set; }
    public string LieuObtention { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
