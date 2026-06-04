using Fintech.Application.UseCases.User.Login;
using Fintech.Domain.Entities;

namespace Fintech.Application.InterfaceService;

public interface ILoginService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
