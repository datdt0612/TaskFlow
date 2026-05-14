using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using TaskFlow.Core.Entities;

namespace TaskFlow.Core.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
