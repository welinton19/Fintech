namespace Fintech.Application.InterfaceService;

public interface ITokenService
{
    string GerarToken(string email, long userId);
    string GerarRefreshToken();                         
    bool ValidarToken(string token);
}
