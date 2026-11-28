using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OnlineStore.ManagerService.Api;
using OnlineStore.ManagerService.Api.Constants;
using OnlineStore.ManagerService.DataAccess;
using OnlineStore.ManagerService.Models;
using Testcontainers.PostgreSql;

namespace OnlineStore.ManagerService.IntegrationTests;

public class ManagerServiceIntegrationTests : IClassFixture<ManagerServiceApiFixture>
{
    private readonly ManagerServiceApiFixture _fixture;

    public ManagerServiceIntegrationTests(ManagerServiceApiFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task RootEndpoint_ReturnsGrpcHint()
    {
        using var client = _fixture.CreateClient();

        var response = await client.GetAsync("/");
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(response.IsSuccessStatusCode);
        Assert.Contains("gRPC", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GraphQlIntrospection_ReturnsQueryFields()
    {
        using var client = _fixture.CreateClient();
        var json = await ExecuteGraphQlAsync(client, "query { __type(name: \"ManagerQuery\") { fields { name } } }");

        var fields = json.RootElement.GetProperty("data").GetProperty("__type").GetProperty("fields");
        Assert.True(fields.GetArrayLength() > 0);
    }

    [Fact]
    public async Task GetShops_ReturnsEmpty_WhenNoShopsExist()
    {
        await _fixture.ResetAndSeedAsync();
        using var client = _fixture.CreateClient();

        var json = await ExecuteGetShopsAsync(client);
        var names = ExtractShopNames(json);

        Assert.Empty(names);
    }

    [Fact]
    public async Task GetShops_ReturnsOnlyPublicShops()
    {
        await _fixture.ResetAndSeedAsync(
            CreateShop("public-shop", isPublic: true, isDeleted: false),
            CreateShop("private-shop", isPublic: false, isDeleted: false));
        using var client = _fixture.CreateClient();

        var json = await ExecuteGetShopsAsync(client);
        var names = ExtractShopNames(json);

        Assert.Single(names);
        Assert.Contains("public-shop", names);
    }

    [Fact]
    public async Task GetShops_ExcludesDeletedShops()
    {
        await _fixture.ResetAndSeedAsync(
            CreateShop("deleted-shop", isPublic: true, isDeleted: true),
            CreateShop("active-shop", isPublic: true, isDeleted: false));
        using var client = _fixture.CreateClient();

        var json = await ExecuteGetShopsAsync(client);
        var names = ExtractShopNames(json);

        Assert.Single(names);
        Assert.DoesNotContain("deleted-shop", names);
    }

    [Fact]
    public async Task GetShops_ReturnsDescription()
    {
        await _fixture.ResetAndSeedAsync(CreateShop("described", isPublic: true, isDeleted: false, description: "hello"));
        using var client = _fixture.CreateClient();

        var json = await ExecuteGetShopsAsync(client);
        var dataNode = FindDataNode(json, await ResolveGetShopsFieldNameAsync(client));
        var item = dataNode.TryGetProperty("items", out var items)
            ? items.EnumerateArray().First()
            : dataNode.EnumerateArray().First();

        Assert.Equal("hello", item.GetProperty("description").GetString());
    }

    [Fact]
    public async Task GetShops_ReturnsMultipleVisibleShops()
    {
        await _fixture.ResetAndSeedAsync(
            CreateShop("shop-a", isPublic: true, isDeleted: false),
            CreateShop("shop-b", isPublic: true, isDeleted: false));
        using var client = _fixture.CreateClient();

        var json = await ExecuteGetShopsAsync(client);
        var names = ExtractShopNames(json);

        Assert.Equal(2, names.Count);
        Assert.Contains("shop-a", names);
        Assert.Contains("shop-b", names);
    }

    [Fact]
    public async Task GraphQlEndpoint_ReturnsBadRequest_ForInvalidPayload()
    {
        using var client = _fixture.CreateClient();

        var response = await client.PostAsync(ServiceConstants.GraphQLPath, new StringContent("{}", Encoding.UTF8, "application/json"));

        Assert.False(response.IsSuccessStatusCode);
    }

    private async Task<JsonDocument> ExecuteGetShopsAsync(HttpClient client)
    {
        var fieldName = await ResolveGetShopsFieldNameAsync(client);
        var query = $"query {{ {fieldName} {{ items {{ name description }} }} }}";

        return await ExecuteGraphQlAsync(client, query);
    }

    private static async Task<JsonDocument> ExecuteGraphQlAsync(HttpClient client, string query)
    {
        var payload = JsonSerializer.Serialize(new { query });
        var response = await client.PostAsync(ServiceConstants.GraphQLPath, new StringContent(payload, Encoding.UTF8, "application/json"));
        var text = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();
        return JsonDocument.Parse(text);
    }

    private async Task<string> ResolveGetShopsFieldNameAsync(HttpClient client)
    {
        var json = await ExecuteGraphQlAsync(client, "query { __type(name: \"ManagerQuery\") { fields { name } } }");
        var fields = json.RootElement.GetProperty("data").GetProperty("__type").GetProperty("fields").EnumerateArray();

        var names = fields
            .Select(x => x.GetProperty("name").GetString())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Cast<string>()
            .ToList();

        var candidates = new[] { "getShops", "shops" };
        var field = candidates.FirstOrDefault(candidate =>
            names.Any(existing => string.Equals(existing, candidate, StringComparison.OrdinalIgnoreCase)));

        return field ?? throw new InvalidOperationException($"getShops field not found. Available: {string.Join(", ", names)}");
    }

    private static List<string> ExtractShopNames(JsonDocument document)
    {
        var data = document.RootElement.GetProperty("data");
        var field = data.EnumerateObject().Single().Value;

        if (field.ValueKind == JsonValueKind.Array)
        {
            return field.EnumerateArray().Select(x => x.GetProperty("name").GetString() ?? string.Empty).ToList();
        }

        var items = field.GetProperty("items");
        return items.EnumerateArray().Select(x => x.GetProperty("name").GetString() ?? string.Empty).ToList();
    }

    private static JsonElement FindDataNode(JsonDocument document, string field)
        => document.RootElement.GetProperty("data").GetProperty(field);

    private static Shop CreateShop(string name, bool isPublic, bool isDeleted, string description = "description")
    {
        var owner = new User
        {
            Id = Guid.NewGuid(),
            Username = "owner",
            Email = $"{Guid.NewGuid():N}@owner.test",
            Role = "User"
        };

        return new Shop
        {
            Name = name,
            Description = description,
            IsPublic = isPublic,
            IsDeleted = isDeleted,
            Owner = owner,
            OwnerId = owner.Id
        };
    }
}

public sealed class ManagerServiceApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("managerdb")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    public Task InitializeAsync() => _postgres.StartAsync();

    public new async Task DisposeAsync() => await _postgres.DisposeAsync();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development");
        Environment.SetEnvironmentVariable("ConnectionString", _postgres.GetConnectionString());
        Environment.SetEnvironmentVariable("KAFKA_BROKERS", "localhost:19092");
        Environment.SetEnvironmentVariable("SCHEMA_REGISTRY_URL", "http://localhost:18081");
        Environment.SetEnvironmentVariable("JWT:ValidAudience", "tests");
        Environment.SetEnvironmentVariable("JWT:ValidIssuer", "tests");
        Environment.SetEnvironmentVariable("JWT:Secret", "integration-tests-secret-key-123456");
        Environment.SetEnvironmentVariable("CORS_ORIGINS", "http://localhost");

        builder.UseEnvironment("Development");
    }

    public async Task ResetAndSeedAsync(params Shop[] shops)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ManagerDbContext>();
        await db.Database.EnsureCreatedAsync();

        db.Set<ShopAccess>().RemoveRange(db.Set<ShopAccess>());
        db.Shops.RemoveRange(db.Shops);
        db.Users.RemoveRange(db.Users);

        if (shops.Length > 0)
        {
            db.Shops.AddRange(shops);
        }

        await db.SaveChangesAsync();
    }
}
