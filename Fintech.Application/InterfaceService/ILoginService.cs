using Fintech.Application.UseCases.User.Login;


namespace Fintech.Application.InterfaceService;

public interface ILoginService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
