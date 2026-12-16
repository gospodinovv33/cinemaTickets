
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using CinemaTickets.Tests.Helpers;
using Xunit;

namespace CinemaTickets.Tests.Services;

public class ProducersServiceTests
{
    [Fact]
    public async Task DeleteAsync_ShouldDeleteProducer_WithoutDeletingActor()
    {
        // Arrange
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var actor = new Actor
        {
            Id = 1,
            FullName = "Test Actor",
            Bio = "Actor biography",
            ProfilePictureURL = "actor.jpg"
        };

        var producer = new Producer
        {
            Id = 2,
            FullName = "Test Producer",
            Bio = "Producer biography",
            ProfilePictureURL = "producer.jpg"
        };

        context.Actors.Add(actor);
        context.Producers.Add(producer);

        await context.SaveChangesAsync();

        var service = new ProducersService(context);

        // Act
        await service.DeleteAsync(producer.Id);

        // Assert
        Assert.Null(await context.Producers.FindAsync(producer.Id));
        Assert.NotNull(await context.Actors.FindAsync(actor.Id));
    }
}
