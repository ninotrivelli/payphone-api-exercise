using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletTransfers.Application;

namespace WalletTransfers.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/movements")]
public sealed class MovementsController(WalletService walletService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovementResponse>>> Get([FromQuery] int? walletId, CancellationToken cancellationToken) =>
        Ok(await walletService.GetMovementsAsync(walletId, cancellationToken));
}
