using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Core.DTOs.Auth;

namespace TaskFlow.Core.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RefreshTokenAsync(string refreshToken);
        Task LogoutAsync(Guid userId);
    }
}
