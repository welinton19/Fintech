using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.Transactio;
using Fintech.Application.UseCases.Transactio.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Fintech.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TransactionController : ControllerBase
{
    private readonly ILogger<TransactionController> _logger;
    private readonly ITransactionService _transactionService;

    public TransactionController(ILogger<TransactionController> logger, ITransactionService transactionService)
    {
        _logger = logger;
        _transactionService = transactionService;
    }

    [HttpPost("criar")]
    public async Task<IActionResult> CriarTransacao([FromBody] CreateTransactionRequest request)
    {
        _logger.LogInformation("Iniciando criação de transação.");
        var createdTransaction = await _transactionService.CreateTransactionAsync(request);
        _logger.LogInformation("Transação criada com sucesso.");
        return CreatedAtAction(nameof(CriarTransacao), new { id = createdTransaction.Id }, createdTransaction);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTransaction([FromRoute] long id)
    {
        var transaction = await _transactionService.GetTransactionByIdAsync(id);
        return Ok(transaction);
    }

    [HttpGet("todos")]
    public async Task<IActionResult> GetAllTransactions()
    {
        var transactions = await _transactionService.GetAllTransactionsAsync();
        return Ok(transactions);
    }

    [HttpPut("atualizar/{id}")]
    public async Task<IActionResult> UpdateTransaction([FromBody] UpdateTransactionRequest request)
    {
        var updatedTransaction = await _transactionService.UpdateTransactionAsync(request);
        return Ok(updatedTransaction);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaction([FromRoute] long id)
    {
        await _transactionService.DeleteTransactionAsync(id);
        return NoContent();
    }
}
