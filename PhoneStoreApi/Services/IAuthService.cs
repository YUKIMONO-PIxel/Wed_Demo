namespace PhoneStoreApi.Services;

using PhoneStoreApi.DTOs.Auth;
using PhoneStoreApi.Models;

public interface IAuthService
{
    Task<User> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}
