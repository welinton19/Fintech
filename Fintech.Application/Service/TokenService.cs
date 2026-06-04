using Fintech.Application.Auth;
using Fintech.Application.InterfaceService;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Fintech.Application.Service;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;

    public TokenService(JwtSettings jwtSettings)
    {
        _jwtSettings = jwtSettings;
    }

    public string GerarRefreshToken()
    {
        throw new NotImplementedException();
    }

    public string GerarToken(string email, long userId)
    {
        throw new NotImplementedException();
    }

    public bool ValidarToken(string token)
    {
        throw new NotImplementedException();
    }
}
