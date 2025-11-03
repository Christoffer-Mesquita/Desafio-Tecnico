namespace Backend.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(string email, string nome, string role);
    string GenerateRefreshToken();
    bool ValidateToken(string token);
    string? GetEmailFromToken(string token);
}

