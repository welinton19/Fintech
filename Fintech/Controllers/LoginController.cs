using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.User.Login;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fintech.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController : ControllerBase
{
    private readonly ILogger<LoginController> _logger;
    private readonly ILoginService _loginService;
    
    public LoginController(ILogger<LoginController> _logger, ILoginService _loginService)
    {
        this._logger = _logger;
        this._loginService = _loginService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
       var result = await _loginService.LoginAsync(loginRequest);
       return Ok(result);
    }
}
