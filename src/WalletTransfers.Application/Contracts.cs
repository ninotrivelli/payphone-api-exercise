using WalletTransfers.Domain;

namespace WalletTransfers.Application;

public interface IWalletRepository
{
    Task AddAsync(Wallet wallet, CancellationToken cancellationToken);
    Task<bool> ExistsByDocumentIdAsync(DocumentId documentId, CancellationToken cancellationToken);
    Task<Wallet?> GetByIdAsync(int id, CancellationToken cancellationToken);
}

public interface IMovementRepository
{
    Task AddRangeAsync(IEnumerable<Movement> movements, CancellationToken cancellationToken);
    Task<IReadOnlyList<Movement>> GetAsync(int? walletId, CancellationToken cancellationToken);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
