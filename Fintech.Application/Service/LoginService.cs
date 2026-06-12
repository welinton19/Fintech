using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.User.Login;
using Fintech.Domain.IRepository;

namespace Fintech.Application.Service;

public class LoginService : ILoginService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public LoginService(IUserRepository userRepository, IPasswordService passwordService, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
            throw new UnauthorizedAccessException("Email ou senha inválidos.");


        var senhaValida = _passwordService.Verify(request.Password, user.PasswordHash);
        if (!senhaValida)
            throw new UnauthorizedAccessException("Email ou senha inválidos.");

        var token = _tokenService.GerarToken(user.Email, user.Id);


        return new LoginResponse
        {
            Token = token,
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            ExpiresAt = DateTime.UtcNow.AddHours(8)
        };
    }
}

