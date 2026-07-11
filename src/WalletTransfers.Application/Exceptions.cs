namespace WalletTransfers.Application;

public sealed class NotFoundException(string resource) : Exception($"{resource} was not found.");

public sealed class ConflictException(string message) : Exception(message);
