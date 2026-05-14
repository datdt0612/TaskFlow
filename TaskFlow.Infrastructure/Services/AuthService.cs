using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Core.DTOs.Auth;
using TaskFlow.Core.Entities;
using TaskFlow.Core.Interfaces;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IJwtService jwtService, IConfiguration config)
        {
            _context = context;
            _jwtService = jwtService;
            _config = config;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            // Kiểm tra email đã tồn tại chưa
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
                throw new Exception("Email already exists");

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email.ToLower().Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                RefreshToken = _jwtService.GenerateRefreshToken(),
                RefreshTokenExpiry = DateTime.UtcNow.AddDays(
                    double.Parse(_config["JwtSettings:RefreshTokenExpiryDays"]!))
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return BuildAuthResponse(user);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email.ToLower().Trim());

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new Exception("Invalid email or password");

            // Cấp refresh token mới mỗi lần login
            user.RefreshToken = _jwtService.GenerateRefreshToken();
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(
                double.Parse(_config["JwtSettings:RefreshTokenExpiryDays"]!));
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return BuildAuthResponse(user);
        }

        public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
                throw new Exception("Invalid or expired refresh token");

            // Xoay vòng refresh token — bảo mật hơn
            user.RefreshToken = _jwtService.GenerateRefreshToken();
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(
                double.Parse(_config["JwtSettings:RefreshTokenExpiryDays"]!));
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return BuildAuthResponse(user);
        }

        public async Task LogoutAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return;

            // Xóa refresh token — vô hiệu hóa session
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        // Helper — tránh lặp code
        private AuthResponse BuildAuthResponse(User user)
        {
            return new AuthResponse
            {
                AccessToken = _jwtService.GenerateAccessToken(user),
                RefreshToken = user.RefreshToken!,
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(
                    double.Parse(_config["JwtSettings:AccessTokenExpiryMinutes"]!)),
                User = new UserInfo
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    AvatarUrl = user.AvatarUrl
                }
            };
        }

    }
}
