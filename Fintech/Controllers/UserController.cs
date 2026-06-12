using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.Account.CreayeAcount;
using Fintech.Application.UseCases.User.CreateUser;
using Fintech.Application.UseCases.User.UpdateUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fintech.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly ILogger<UserController> _logger;
    private readonly IUserService _userService;

    public UserController(ILogger<UserController> logger, IUserService userService)
    {
        _logger = logger;
        _userService = userService;
    }

    [HttpPost("criar")]
    public async Task<IActionResult> CriarUser([FromBody] CreateUserRequest user)
    {
        _logger.LogInformation("Iniciando criação de usuário.");
        var createdUser = await _userService.CreateUserAsync(user);
        _logger.LogInformation("Usuário criado com sucesso.");
        return CreatedAtAction(nameof(CriarUser), new { id = createdUser.Id }, createdUser);
    }

    [HttpGet("todos")]
    public async Task<IActionResult> ObterTodosUsuarios()
    {
        _logger.LogInformation("Iniciando obtenção de todos os usuários.");
        var usuarios = await _userService.GetAllUsersAsync();
        _logger.LogInformation("Usuários obtidos com sucesso.");
        return Ok(usuarios);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterUsuarioPorId(long id)
    {
        _logger.LogInformation("Iniciando obtenção de usuário por ID.");
        var user = await _userService.GetUserByIdAsync(id);
        _logger.LogInformation("Usuário obtido com sucesso.");
        return Ok(user);
    }

    [HttpGet("email/{email}")]
    [Authorize]
    public async Task<IActionResult> ObterUsuarioPorEmail(string email)
    {
        _logger.LogInformation("Iniciando obtenção de usuário por email.");
        var user = await _userService.GetUserByEmailAsync(email);
        _logger.LogInformation("Usuário obtido com sucesso.");
        return Ok(user);
    }

    [HttpGet("cpf/{cpf}")]
    [Authorize]
    public async Task<IActionResult> ObterUsuarioPorCpf(string cpf)
    {
        _logger.LogInformation("Iniciando obtenção de usuário por CPF.");
        var user = await _userService.GetUserByCpfAsync(cpf);
        _logger.LogInformation("Usuário obtido com sucesso.");
        return Ok(user);
    }

    [HttpPut("atualizar")]
    [Authorize]
    public async Task<IActionResult> AtualizarUsuario([FromBody] UserUpdateRequest user)
    {
        _logger.LogInformation("Iniciando atualização de usuário.");
        var updatedUser = await _userService.UpdateUserAsync(user);
        _logger.LogInformation("Usuário atualizado com sucesso.");
        return Ok(updatedUser);
    }

    [HttpDelete("deletar/{id}")]
    [Authorize]
    public async Task<IActionResult> DeletarUsuario(long id)
    {
        _logger.LogInformation("Iniciando deleção de usuário.");
        await _userService.DeleteUserAsync(id);
        _logger.LogInformation("Usuário deletado com sucesso.");
        return NoContent();
    }
}
