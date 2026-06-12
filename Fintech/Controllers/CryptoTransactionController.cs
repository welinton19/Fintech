using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.CryptoTransaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fintech.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CryptoTransactionController : ControllerBase
{
    private readonly ILogger<CryptoTransactionController> _logger;
    private readonly ICryptoTransactionService _cryptoTransactionService;

    public CryptoTransactionController(ILogger<CryptoTransactionController> logger, ICryptoTransactionService cryptoTransactionService)
    {
        _logger = logger;
        _cryptoTransactionService = cryptoTransactionService;
    }

    [HttpPost("criar")]
    public async Task<IActionResult> CriarTransasaoCrypto([FromBody] CreateCryptoTransactionRequest createCrypto) 
    {
        _logger.LogInformation("Create Crypto Transaction");
        var create = await _cryptoTransactionService.CreateCryptoTransactionAsync(createCrypto);
        _logger.LogInformation($"Crypto transaction created: {create}");
        return CreatedAtAction(nameof(CriarTransasaoCrypto), create);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCryptoTransactionById([FromRoute] long id) 
    {
        var crypto = await _cryptoTransactionService.GetCryptoTransactionByIdAsync(id);
        return Ok(crypto);
    }

    [HttpGet("todos")]
    public async Task<IActionResult> GettCryptoTransactionAll() 
    {
        var allCryptoTransaction = await _cryptoTransactionService.GetAllCryptoTransactionsAsync();
        return Ok(allCryptoTransaction);
    }

    [HttpPut("atualizar{id}")]
    public async Task<IActionResult> UpdateCryptoTransaction([FromBody] UpdateCryptoTransactionRequest updateCryptoTransaction) 
    {
        var updateCrypto = await _cryptoTransactionService.UpdateCryptoTransactionAsync(updateCryptoTransaction);
        return Ok(updateCrypto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCryptoTransaction([FromRoute] long id) 
    {
        var delet = await _cryptoTransactionService.DeleteCryptoTransactionAsync(id);
         _logger.LogInformation("Delet Crypto Transaction");
        return Ok();
    }
}
