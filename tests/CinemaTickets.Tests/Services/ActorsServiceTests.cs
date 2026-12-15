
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
            new Actor
            {
                FullName = "Actor One",
                Bio = "Bio One",
                ProfilePictureURL = "one.jpg"
            },
            new Actor
            {
                FullName = "Actor Two",
                Bio = "Bio Two",
                ProfilePictureURL = "two.jpg"
            });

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
}
