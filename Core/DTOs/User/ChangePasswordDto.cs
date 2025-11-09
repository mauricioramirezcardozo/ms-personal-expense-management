namespace Core.DTOs.User;

public class ChangePasswordDto
{
    public string VerifyPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
