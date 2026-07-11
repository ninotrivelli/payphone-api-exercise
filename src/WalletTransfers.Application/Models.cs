namespace WalletTransfers.Application;

public sealed record CreateWalletCommand(string DocumentId, string Name, decimal InitialBalance);

public sealed record TransferCommand(int SourceWalletId, int DestinationWalletId, decimal Amount);

public sealed record WalletResponse(int Id, string DocumentId, string Name, decimal Balance, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);

public sealed record MovementResponse(int Id, int WalletId, decimal Amount, string Type, DateTimeOffset CreatedAt);

public sealed record TransferResponse(int SourceWalletId, int DestinationWalletId, decimal Amount);
