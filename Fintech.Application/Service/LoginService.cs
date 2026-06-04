using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.User.Login;

namespace Fintech.Application.Service;

public class LoginService : ILoginService
{
    public Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        throw new NotImplementedException();
    }

    
}
