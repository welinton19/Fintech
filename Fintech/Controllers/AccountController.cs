using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.Account.CreayeAcount;
using Fintech.Application.UseCases.Account.UpdateAccount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fintech.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly ILogger<AccountController> _logger;
    private readonly IAccountService _accountservice;

    public AccountController(ILogger<AccountController> logger, IAccountService accountservice)
    {
        _logger = logger;
        _accountservice = accountservice;
    }

    [HttpPost("cirar-conta")]
    public async Task<IActionResult> CriarConta([FromBody] CreateAccountRequest createAccountRequest)
    {
        _logger.LogInformation("Create new Account");
        var create = await _accountservice.CreateAccountAsync(createAccountRequest);
        _logger.LogInformation($"Creating {create}");
        return CreatedAtAction(nameof(CriarConta), create);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAccountById([FromRoute] long Id) 
    {
        var account = await _accountservice.GetAccountByIdAsync(Id);
        return Ok(account);
    }

    [HttpGet("todos")]
    public async Task<IActionResult> GetAllAccounts() 
    {
        var all = await _accountservice.GetAllAccountsAsync();
        return Ok(all);
    }

    [HttpPut("atualizar{id}")]
    public async Task<IActionResult> UpdateAccount([FromBody] UpdateAccountRequest updateAccount) 
    {
        var update = await _accountservice.UpdateAccountAsync(updateAccount);
        return Ok(update);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletAccont([FromRoute] long Id) 
    {
        var delet = await _accountservice.DeleteAccountAsync(Id);
        return Ok(delet);
    }
}
