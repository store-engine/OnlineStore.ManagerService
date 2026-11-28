using FluentValidation;
using HotChocolate;
using HotChocolate.Execution;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using OnlineStore.ManagerService.Api.Errors;
using OnlineStore.ManagerService.Core.Exceptions.Shop;
using OnlineStore.ManagerService.Core.Handlers.GetShops;
using OnlineStore.ManagerService.Core.Mediatr;
using OnlineStore.ManagerService.DataAccess;
using OnlineStore.ManagerService.Models;

namespace OnlineStore.ManagerService.UnitTests;

public class ManagerServiceUnitTests
{
    [Fact]
    public async Task GetShopsHandler_ReturnsOnlyPublicNotDeletedShops()
    {
        using var provider = CreateProvider();
        await SeedShops(provider, CreateShop("Visible", "d", isPublic: true, isDeleted: false));
        await SeedShops(provider, CreateShop("Private", "d", isPublic: false, isDeleted: false));

        var handler = new GetShopsHandler(provider, NullLogger<GetShopsHandler>.Instance);
        var result = (await handler.Handle(new GetShopsQuery(), CancellationToken.None)).ToList();

        Assert.Single(result);
        Assert.Equal("Visible", result[0].Name);
    }

    [Fact]
    public async Task GetShopsHandler_MapsDescription()
    {
        using var provider = CreateProvider();
        await SeedShops(provider, CreateShop("Visible", "shop-description", isPublic: true, isDeleted: false));

        var handler = new GetShopsHandler(provider, NullLogger<GetShopsHandler>.Instance);
        var result = (await handler.Handle(new GetShopsQuery(), CancellationToken.None)).Single();

        Assert.Equal("shop-description", result.Description);
    }

    [Fact]
    public async Task GetShopsHandler_ReturnsEmpty_WhenNoShops()
    {
        using var provider = CreateProvider();

        var handler = new GetShopsHandler(provider, NullLogger<GetShopsHandler>.Instance);
        var result = await handler.Handle(new GetShopsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetShopsHandler_ExcludesDeletedShops()
    {
        using var provider = CreateProvider();
        await SeedShops(provider, CreateShop("Deleted", "d", isPublic: true, isDeleted: true));

        var handler = new GetShopsHandler(provider, NullLogger<GetShopsHandler>.Instance);
        var result = await handler.Handle(new GetShopsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetShopsHandler_ExcludesPrivateShops()
    {
        using var provider = CreateProvider();
        await SeedShops(provider, CreateShop("Private", "d", isPublic: false, isDeleted: false));

        var handler = new GetShopsHandler(provider, NullLogger<GetShopsHandler>.Instance);
        var result = await handler.Handle(new GetShopsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public void GraphQLErrorFilter_ReturnsOriginalError_WhenExceptionIsNull()
    {
        var filter = new GraphQLErrorFilter();
        var error = ErrorBuilder.New().SetMessage("original").Build();

        var actual = filter.OnError(error);

        Assert.Equal("original", actual.Message);
    }

    [Fact]
    public void GraphQLErrorFilter_MapsBaseErrorException()
    {
        var filter = new GraphQLErrorFilter();
        IError error = ErrorBuilder.New().SetMessage("placeholder").SetException(new ShopNotFoundError("not-found")).Build();

        var actual = filter.OnError(error);

        Assert.Equal("not-found", actual.Message);
        Assert.Equal("SHOP_NOT_FOUND", actual.Code);
    }

    [Fact]
    public void GraphQLErrorFilter_MapsUnknownExceptionWithEmptyMessage()
    {
        var filter = new GraphQLErrorFilter();
        IError error = ErrorBuilder.New().SetMessage("placeholder").SetException(new InvalidOperationException("boom")).Build();

        var actual = filter.OnError(error);

        Assert.Equal("boom", actual.Message);
        Assert.Null(actual.Code);
    }

    [Fact]
    public async Task GenericPipelineBehavior_CallsNext_WhenValidatorMissing()
    {
        var pipeline = new GenericPipelineBehavior<NoValidatorRequest, string>();
        var wasCalled = false;

        var response = await pipeline.Handle(new NoValidatorRequest(), () =>
        {
            wasCalled = true;
            return Task.FromResult("ok");
        }, CancellationToken.None);

        Assert.True(wasCalled);
        Assert.Equal("ok", response);
    }

    [Fact]
    public async Task GenericPipelineBehavior_Throws_WhenValidatorFails()
    {
        var pipeline = new GenericPipelineBehavior<ValidatedRequest, string>();

        await Assert.ThrowsAsync<ValidationException>(() => pipeline.Handle(new ValidatedRequest { Name = "" }, () => Task.FromResult("ok"), CancellationToken.None));
    }

    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        var databaseName = Guid.NewGuid().ToString();
        services.AddDbContext<ManagerDbContext>(opts => opts.UseInMemoryDatabase(databaseName));
        return services.BuildServiceProvider();
    }

    private static async Task SeedShops(ServiceProvider provider, params Shop[] shops)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ManagerDbContext>();
        db.Shops.AddRange(shops);
        await db.SaveChangesAsync();
    }

    private static Shop CreateShop(string name, string description, bool isPublic, bool isDeleted)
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
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            IsPublic = isPublic,
            IsDeleted = isDeleted,
            Owner = owner,
            OwnerId = owner.Id
        };
    }

    public sealed class NoValidatorRequest;

    public sealed class ValidatedRequest
    {
        public string Name { get; set; } = string.Empty;
    }

    public sealed class ValidatedRequestValidator : AbstractValidator<ValidatedRequest>
    {
        public ValidatedRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}
