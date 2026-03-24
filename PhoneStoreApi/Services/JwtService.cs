// File: Services/JwtService.cs
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PhoneStoreApi.Models;          // <-- import model User

namespace PhoneStoreApi.Services
{
    public class JwtService : IJwtService
    {
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int    _expiresInMinutes;

        public JwtService(IConfiguration configuration)
        {
            // Đọc các giá trị từ appsettings.json (hoặc User Secrets / env vars)
            var jwtSection = configuration.GetSection("Jwt");
            _secretKey = jwtSection["SecretKey"]
                ?? throw new InvalidOperationException("Jwt:SecretKey is missing.");
            _issuer    = jwtSection["Issuer"]
                ?? throw new InvalidOperationException("Jwt:Issuer is missing.");
            _audience = jwtSection["Audience"]
                ?? throw new InvalidOperationException("Jwt:Audience is missing.");

            // Nếu không có ExpiresInMinutes → dùng mặc định 120 phút
            if (!int.TryParse(jwtSection["ExpiresInMinutes"], out _expiresInMinutes))
                _expiresInMinutes = 120;
        }

        public string GenerateToken(User user)
        {
            // 1️⃣ Key & credentials
            var key        = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 2️⃣ Claims – chứa thông tin cần thiết để xác thực/ủy quyền
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),               // subject
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),            // id
                new Claim(ClaimTypes.Role, user.Role)                               // role (Admin / User)
            };

            // 3️⃣ Tạo token
            var token = new JwtSecurityToken(
                issuer:   _issuer,
                audience: _audience,
                claims:  claims,
                expires: DateTime.UtcNow.AddMinutes(_expiresInMinutes),
                signingCredentials: credentials);

            // 4️⃣ Serialise thành chuỗi
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
