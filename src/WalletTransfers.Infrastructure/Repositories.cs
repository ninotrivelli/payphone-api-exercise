using Microsoft.EntityFrameworkCore;
using WalletTransfers.Application;
using WalletTransfers.Domain;

namespace WalletTransfers.Infrastructure;

public sealed class WalletRepository(WalletTransfersDbContext dbContext) : IWalletRepository
{
    public Task AddAsync(Wallet wallet, CancellationToken cancellationToken) => dbContext.Wallets.AddAsync(wallet, cancellationToken).AsTask();

    public Task<bool> ExistsByDocumentIdAsync(DocumentId documentId, CancellationToken cancellationToken) =>
        dbContext.Wallets.AnyAsync(wallet => wallet.DocumentId.Value == documentId.Value, cancellationToken);

    public Task<Wallet?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Wallets.SingleOrDefaultAsync(wallet => wallet.Id == id, cancellationToken);
}

public sealed class MovementRepository(WalletTransfersDbContext dbContext) : IMovementRepository
{
    public Task AddRangeAsync(IEnumerable<Movement> movements, CancellationToken cancellationToken) =>
        dbContext.Movements.AddRangeAsync(movements, cancellationToken);

    public async Task<IReadOnlyList<Movement>> GetAsync(int? walletId, CancellationToken cancellationToken)
    {
        var query = dbContext.Movements.AsNoTracking();

        if (walletId is not null)
        {
            query = query.Where(movement => movement.WalletId == walletId);
        }

        var movements = await query.ToListAsync(cancellationToken);
        return movements.OrderByDescending(movement => movement.CreatedAt).ToList();
    }
}

public sealed class UnitOfWork(WalletTransfersDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
