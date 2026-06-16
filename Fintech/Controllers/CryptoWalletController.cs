using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.CryptoWallet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fintech.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CryptoWalletController : ControllerBase
{
    private readonly ILogger<CryptoWalletController> _logger;
    private readonly ICryptoWalletService _cryptoWalletService;

    public CryptoWalletController(ILogger<CryptoWalletController> logger, ICryptoWalletService cryptoWalletService)
    {
        _logger = logger;
        _cryptoWalletService = cryptoWalletService;
    }

    [HttpPost("criar")]
    public async Task<IActionResult> CreateCryptoWallet([FromBody] CreateCryptoWalletRequest request)
    {
        _logger.LogInformation("Create Crypto Wallet");
        var wallet = await _cryptoWalletService.CreateCryptoWalletAsync(request);
        _logger.LogInformation("wallet finished in create");
        return CreatedAtAction(nameof(CreateCryptoWallet), wallet);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCryptoWalletById([FromRoute] long id)
    {
        var wallet = await _cryptoWalletService.GetCryptoWalletByIdAsync(id);
        return Ok(wallet);
    }

    [HttpGet("todos")]
    public async Task<IActionResult> GetCryptoWalletAll()
    {
        var walletall = await _cryptoWalletService.GetAllCryptoWalletsAsync();
        return Ok(walletall);
    }

    [HttpPut("atualizar{id}")]
    public async Task<IActionResult> UpdateWalletCrypto([FromBody] UpdateCryptoWalletRequest request) 
    {
        var updatewallet = await _cryptoWalletService.UpdateCryptoWalletAsync(request);
        return Ok(updatewallet);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletCryptoWallet([FromRoute] long id) 
    {
        var deletwallet = await _cryptoWalletService.DeleteCryptoWalletAsync(id);
        return Ok($"{deletwallet}/{id}");
    }
}
