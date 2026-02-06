using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Month03.Payment.Application.DTOs;
using Month03.Payment.Application.Interfaces;
using Month03.Payment.Application.Services;

namespace Month03.Payment.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransfersController : ControllerBase
{
    private readonly TransferService _transferService;
    private readonly ICurrentUserService _currentUser;

    public TransfersController(TransferService transferService, ICurrentUserService currentUser)
    {
        _transferService = transferService;
        _currentUser = currentUser;
    }

    [HttpPost]
    public async Task<IActionResult> Transfer([FromBody] TransferRequestDto request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
        {
            return Unauthorized();
        }

        var result = await _transferService.TransferAsync(request, _currentUser.UserId.Value, cancellationToken);
        return Ok(result);
    }
}

