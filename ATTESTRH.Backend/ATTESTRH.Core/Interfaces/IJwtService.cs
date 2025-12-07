using ATTESTRH.Core.Entities;

namespace ATTESTRH.Core.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user, List<string> roles, List<string> eds);
    bool ValidateToken(string token);
    string? GetMatriculeFromToken(string token);
    List<string> GetRolesFromToken(string token);
}
