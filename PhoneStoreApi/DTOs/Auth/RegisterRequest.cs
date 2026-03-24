using System.ComponentModel.DataAnnotations;

namespace PhoneStoreApi.DTOs.Auth;

public class RegisterRequest
{
    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    // Nếu muốn người dùng đăng ký làm admin (cẩn thận!)
    public string? Role { get; set; }
}
