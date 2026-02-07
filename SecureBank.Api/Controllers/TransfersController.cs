using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureBank.Application.Common.Interfaces;
using SecureBank.Application.DTOs;
using SecureBank.Application.Services;

namespace SecureBank.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize(Roles = "User")]
public class TransfersController : ControllerBase
{
    private readonly IMoneyService _money;
    private readonly ITransactionService _transactions;
    private readonly ICurrentUserService _currentUser;

    public TransfersController(IMoneyService money, ITransactionService transactions, ICurrentUserService currentUser)
    {
        _money = money;
        _transactions = transactions;
        _currentUser = currentUser;
    }

    [HttpPost("accounts/deposit")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        await _money.DepositAsync(userId, request, cancellationToken);
        return NoContent();
    }

    [HttpPost("accounts/withdraw")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Withdraw([FromBody] WithdrawRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        await _money.WithdrawAsync(userId, request, cancellationToken);
        return NoContent();
    }

    /// <summary>Transfer by IBAN only. fromIban must belong to the authenticated user.</summary>
    [HttpPost("transfers")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        await _money.TransferAsync(userId, request, cancellationToken);
        return NoContent();
    }

    [HttpGet("transactions/accounts/{accountId:guid}")]
    [ProducesResponseType(typeof(PagedResultDto<TransactionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResultDto<TransactionDto>>> GetAccountTransactions(
        Guid accountId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var result = await _transactions.GetAccountTransactionsAsync(accountId, userId, page, pageSize, cancellationToken);
        return Ok(result);
    }

    /// <summary>Get transactions for an account by IBAN (user must own the account).</summary>
    [HttpGet("transactions")]
    [ProducesResponseType(typeof(PagedResultDto<TransactionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResultDto<TransactionDto>>> GetTransactionsByIban(
        [FromQuery] string iban,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var result = await _transactions.GetAccountTransactionsByIbanAsync(iban, userId, page, pageSize, cancellationToken);
        return Ok(result);
    }
}
