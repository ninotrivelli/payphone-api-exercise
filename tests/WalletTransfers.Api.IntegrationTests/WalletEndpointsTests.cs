using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using WalletTransfers.Application;
using WalletTransfers.Api.Controllers;

namespace WalletTransfers.Api.IntegrationTests;

public sealed class WalletEndpointsTests(WalletApiFactory factory) : IClassFixture<WalletApiFactory>
{
    [Fact]
    public async Task Transfer_CreatesDebitAndCreditMovements()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await GetTokenAsync(client));

        var source = await CreateWalletAsync(client, "12345678", "Ada Lovelace", 100);
        var destination = await CreateWalletAsync(client, "87654321", "Grace Hopper", 20);

        var response = await client.PostAsJsonAsync("/api/transfers", new TransferCommand(source.Id, destination.Id, 25));
        var movements = await client.GetFromJsonAsync<List<MovementResponse>>("/api/movements");

        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        Assert.NotNull(movements);
        Assert.Equal(2, movements.Count);
        Assert.Contains(movements, movement => movement.WalletId == source.Id && movement.Type == "Debit" && movement.Amount == 25);
        Assert.Contains(movements, movement => movement.WalletId == destination.Id && movement.Type == "Credit" && movement.Amount == 25);
    }

    [Fact]
    public async Task CreateWallet_RequiresAuthentication()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/wallets", new CreateWalletCommand("11223344", "Katherine Johnson", 10));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<WalletResponse> CreateWalletAsync(HttpClient client, string documentId, string name, decimal initialBalance)
    {
        var response = await client.PostAsJsonAsync("/api/wallets", new CreateWalletCommand(documentId, name, initialBalance));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<WalletResponse>())!;
    }

    private static async Task<string> GetTokenAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest("admin", "admin123!"));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LoginResponse>())!.AccessToken;
    }
}
