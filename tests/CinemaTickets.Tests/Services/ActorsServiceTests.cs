
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using CinemaTickets.Tests.Helpers;
using Xunit;

namespace CinemaTickets.Tests.Services;

public class ActorsServiceTests
{
    [Fact]
    public async Task GetAllAsync_ShouldReturnAllActors()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        context.Actors.AddRange(
            new Actor { FullName = "Actor One", Bio = "Bio 1", ProfilePictureURL = "1.jpg" },
            new Actor { FullName = "Actor Two", Bio = "Bio 2", ProfilePictureURL = "2.jpg" });

        await context.SaveChangesAsync();

        var service = new ActorsService(context);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnActor_WhenActorExists()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var actor = new Actor
        {
            FullName = "Test Actor",
            Bio = "Test Bio",
            ProfilePictureURL = "test.jpg"
        };

        context.Actors.Add(actor);
        await context.SaveChangesAsync();

        var service = new ActorsService(context);

        var result = await service.GetByIdAsync(actor.Id);

        Assert.NotNull(result);
        Assert.Equal("Test Actor", result.FullName);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenActorDoesNotExist()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var service = new ActorsService(context);

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ShouldAddActor()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var service = new ActorsService(context);

        var actor = new Actor
        {
            FullName = "New Actor",
            Bio = "New Bio",
            ProfilePictureURL = "new.jpg"
        };

        await service.AddAsync(actor);

        Assert.NotNull(await context.Actors.FindAsync(actor.Id));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateActor()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var actor = new Actor
        {
            FullName = "Old Name",
            Bio = "Old Bio",
            ProfilePictureURL = "old.jpg"
        };

        context.Actors.Add(actor);
        await context.SaveChangesAsync();

        var service = new ActorsService(context);

        var updatedActor = new Actor
        {
            Id = actor.Id,
            FullName = "Updated Name",
            Bio = "Updated Bio",
            ProfilePictureURL = "updated.jpg"
        };

        await service.UpdateAsync(actor.Id, updatedActor);

        var result = await context.Actors.FindAsync(actor.Id);

        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.FullName);
        Assert.Equal("Updated Bio", result.Bio);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenActorDoesNotExist()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var service = new ActorsService(context);

        var actor = new Actor
        {
            FullName = "Test Actor",
            Bio = "Test Bio",
            ProfilePictureURL = "test.jpg"
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.UpdateAsync(999, actor));
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteActor()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var actor = new Actor
        {
            FullName = "Test Actor",
            Bio = "Test Bio",
            ProfilePictureURL = "test.jpg"
        };

        context.Actors.Add(actor);
        await context.SaveChangesAsync();

        var service = new ActorsService(context);

        await service.DeleteAsync(actor.Id);

        Assert.Null(await context.Actors.FindAsync(actor.Id));
    }

    [Fact]
    public async Task DeleteAsync_ShouldNotThrow_WhenActorDoesNotExist()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var service = new ActorsService(context);

        await service.DeleteAsync(999);

        Assert.Empty(context.Actors);
    }
}
