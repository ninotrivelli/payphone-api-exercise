using WalletTransfers.Domain;

namespace WalletTransfers.Application;

public sealed class WalletService(
    IWalletRepository walletRepository,
    IMovementRepository movementRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<WalletResponse> CreateAsync(CreateWalletCommand command, CancellationToken cancellationToken)
    {
        var documentId = DocumentId.Create(command.DocumentId);

        if (await walletRepository.ExistsByDocumentIdAsync(documentId, cancellationToken))
        {
            throw new ConflictException("A wallet with this document ID already exists.");
        }

        var wallet = Wallet.Open(documentId, command.Name, Money.Create(command.InitialBalance));
        await walletRepository.AddAsync(wallet, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToResponse(wallet);
    }

    public async Task<WalletResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var wallet = await walletRepository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Wallet");
        return ToResponse(wallet);
    }

    public async Task<TransferResponse> TransferAsync(TransferCommand command, CancellationToken cancellationToken)
    {
        var source = await walletRepository.GetByIdAsync(command.SourceWalletId, cancellationToken) ?? throw new NotFoundException("Source wallet");
        var destination = await walletRepository.GetByIdAsync(command.DestinationWalletId, cancellationToken) ?? throw new NotFoundException("Destination wallet");
        var amount = Money.Positive(command.Amount);

        source.Debit(amount);
        destination.Credit(amount);
        await movementRepository.AddRangeAsync([Movement.Debit(source.Id, Money.Create(amount.Amount)), Movement.Credit(destination.Id, Money.Create(amount.Amount))], cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new TransferResponse(source.Id, destination.Id, amount.Amount);
    }

    public async Task<IReadOnlyList<MovementResponse>> GetMovementsAsync(int? walletId, CancellationToken cancellationToken)
    {
        var movements = await movementRepository.GetAsync(walletId, cancellationToken);
        return movements.Select(movement => new MovementResponse(movement.Id, movement.WalletId, movement.Amount.Amount, movement.Type.ToString(), movement.CreatedAt)).ToList();
    }

    private static WalletResponse ToResponse(Wallet wallet) => new(wallet.Id, wallet.DocumentId.Value, wallet.Name, wallet.Balance.Amount, wallet.CreatedAt, wallet.UpdatedAt);
}
