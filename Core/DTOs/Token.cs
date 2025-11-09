namespace Core.DTOs;

public class Token
{
    public string BearerToken { get; set; } = string.Empty;
    public int ExpirationTime { get; set; }
}
