using Core.DTOs;

namespace Core.Interfaces.Auth;

public interface IJwtProvider
{
    public Token GenerateToken(string id, string name);
}
