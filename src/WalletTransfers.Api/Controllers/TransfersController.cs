using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletTransfers.Application;

namespace WalletTransfers.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/transfers")]
public sealed class TransfersController(WalletService walletService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<TransferResponse>> Transfer(TransferCommand command, CancellationToken cancellationToken) =>
        Ok(await walletService.TransferAsync(command, cancellationToken));
}
