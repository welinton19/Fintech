using Fintech.Application.InterfaceService;
using Fintech.Application.UseCases.PixKey.RegisterPixkey;
using Fintech.Application.UseCases.PixKey.UpdatePix;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fintech.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PixKeyController : ControllerBase
{
    private readonly ILogger<PixKeyController> _logger;
    private readonly IPixKeyService _keyService;

    public PixKeyController(ILogger<PixKeyController> logger, IPixKeyService keyService)
    {
        _logger = logger;
        _keyService = keyService;
    }

    [HttpPost("criar")]
    public async Task<IActionResult> CreatePixKey([FromBody] RegisterPixKeyRequest pixKeyRequest) 
    {
        _logger.LogInformation("Create Pix Key.");
        var createpix = await _keyService.RegisterPixKeyAsync(pixKeyRequest);
        _logger.LogInformation($"CreatePixKey: {createpix}");
        return CreatedAtAction(nameof(CreatePixKey), createpix);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPixKeyById([FromRoute] long id) 
    {
        var pixid = await _keyService.GetPixKeyByIdAsync(id);
        return Ok(pixid);
    }

    [HttpGet("todos")]
    public async Task<IActionResult> GetPixKeyByUserId([FromRoute] long id) 
    {
        var pixUser = await _keyService.GetPixKeysByUserIdAsync(id); 
        return Ok(pixUser);
    }

    [HttpPut("atualizar{id}")]
    public async Task<IActionResult> UpdatePixKey([FromBody] UpdatePixKeyRequest pixKeyRequest) 
    {
        var upPix = await _keyService.UpdatePixKeyAsync(pixKeyRequest);
        return Ok(upPix);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletPixKey([FromRoute] long id) 
    {
        var deletpix = await _keyService.DeletePixKeyAsync(id);
        return Ok(deletpix);
    }
}
