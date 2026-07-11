namespace WalletTransfers.Domain;

public sealed class Movement
{
    private Movement()
    {
        Amount = null!;
    }

    private Movement(int walletId, Money amount, MovementType type)
    {
        WalletId = walletId;
        Amount = amount;
        Type = type;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public int WalletId { get; private set; }
    public Money Amount { get; private set; }
    public MovementType Type { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Movement Debit(int walletId, Money amount) => new(walletId, amount, MovementType.Debit);

    public static Movement Credit(int walletId, Money amount) => new(walletId, amount, MovementType.Credit);
}
