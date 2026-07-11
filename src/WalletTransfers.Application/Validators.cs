using FluentValidation;

namespace WalletTransfers.Application;

public sealed class CreateWalletCommandValidator : AbstractValidator<CreateWalletCommand>
{
    public CreateWalletCommandValidator()
    {
        RuleFor(command => command.DocumentId).Matches("^[0-9]{6,12}$");
        RuleFor(command => command.Name).NotEmpty().Length(2, 100);
        RuleFor(command => command.InitialBalance).GreaterThanOrEqualTo(0).LessThanOrEqualTo(1_000_000_000);
    }
}

public sealed class TransferCommandValidator : AbstractValidator<TransferCommand>
{
    public TransferCommandValidator()
    {
        RuleFor(command => command.SourceWalletId).GreaterThan(0);
        RuleFor(command => command.DestinationWalletId).GreaterThan(0).NotEqual(command => command.SourceWalletId);
        RuleFor(command => command.Amount).GreaterThan(0).LessThanOrEqualTo(1_000_000_000).PrecisionScale(18, 2, true);
    }
}
