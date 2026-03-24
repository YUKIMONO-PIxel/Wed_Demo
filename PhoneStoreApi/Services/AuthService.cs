// AuthService.cs
using BCryptHelper = BCrypt.Net.BCrypt;   // <-- alias riêng, không trùng tên BCrypt
using Microsoft.EntityFrameworkCore;
using PhoneStoreApi.Data;
using PhoneStoreApi.DTOs.Auth;
using PhoneStoreApi.Models;

namespace PhoneStoreApi.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IJwtService _jwt;

    public AuthService(AppDbContext db, IJwtService jwt)
    {
        _db  = db;
        _jwt = jwt;
    }

    public async Task<User> RegisterAsync(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Username == request.Username))
            throw new InvalidOperationException("Username already exists.");

        var user = new User
        {
            Username = request.Username,
            Role = request.Role?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true
                   ? "Admin"
                   : "User",
            // <-- dùng alias BCryptHelper
            PasswordHash = BCryptHelper.HashPassword(request.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return user;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Username == request.Username);
        if (user == null) return null;

        // <-- dùng alias BCryptHelper
        if (!BCryptHelper.Verify(request.Password, user.PasswordHash))
            return null;

        var token = _jwt.GenerateToken(user);
        return new AuthResponse { Token = token, Username = user.Username, Role = user.Role };
    }
}
