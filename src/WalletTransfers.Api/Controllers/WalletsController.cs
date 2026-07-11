using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletTransfers.Application;

namespace WalletTransfers.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/wallets")]
public sealed class WalletsController(WalletService walletService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<WalletResponse>> Create(CreateWalletCommand command, CancellationToken cancellationToken)
    {
        var wallet = await walletService.CreateAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = wallet.Id }, wallet);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WalletResponse>> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await walletService.GetByIdAsync(id, cancellationToken));
}
