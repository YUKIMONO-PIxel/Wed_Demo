// File: Services/IJwtService.cs
using PhoneStoreApi.Models;          // <-- thêm import
using System;

namespace PhoneStoreApi.Services
{
    /// <summary>
    /// Service chịu trách nhiệm tạo JWT cho một User.
    /// </summary>
    public interface IJwtService
    {
        /// <summary>
        /// Trả về token JWT đã ký cho người dùng.
        /// </summary>
        /// <param name="user">User hiện tại (đã xác thực)</param>
        /// <returns>Chuỗi JWT</returns>
        string GenerateToken(User user);
    }
}
