namespace WalletTransfers.Domain;

public sealed record Money
{
    public decimal Amount { get; private init; }

    private Money()
    {
    }

    private Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money Create(decimal amount)
    {
        if (amount < 0)
        {
            throw new DomainException("Amount cannot be negative.");
        }

        return new Money(decimal.Round(amount, 2, MidpointRounding.ToEven));
    }

    public static Money Positive(decimal amount)
    {
        var money = Create(amount);

        if (money.Amount == 0)
        {
            throw new DomainException("Amount must be greater than zero.");
        }

        return money;
    }

    public Money Add(Money amount) => Create(Amount + amount.Amount);

    public Money Subtract(Money amount)
    {
        if (amount.Amount > Amount)
        {
            throw new DomainException("Insufficient balance.");
        }

        return Create(Amount - amount.Amount);
    }
}
