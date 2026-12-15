
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using CinemaTickets.Tests.Helpers;
using Xunit;

namespace CinemaTickets.Tests.Services;

public class MoviesServiceTests
{
    [Fact]
    public async Task GetAllAsync_ShouldReturnMoviesWithCinema()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var cinema = new Cinema
        {
            Name = "Test Cinema",
            Description = "Test description",
            Logo = "test.jpg"
        };

        var producer = new Producer
        {
            FullName = "Test Producer",
            Bio = "Test bio",
            ProfilePictureURL = "test.jpg"
        };

        await context.Cinemas.AddAsync(cinema);
        await context.Producers.AddAsync(producer);
        await context.SaveChangesAsync();

        var movie = new Movie
        {
            Name = "Test Movie",
            Description = "Test description",
            Price = 20.50m,
            CinemaId = cinema.Id,
            ProducerId = producer.Id,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddDays(5)
        };

        await context.Movies.AddAsync(movie);
        await context.SaveChangesAsync();

        var service = new MoviesService(context);

        var result = await service.GetAllAsync();

        Assert.Single(result);
        Assert.NotNull(result.First().Cinema);
        Assert.Equal("Test Cinema", result.First().Cinema.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenMovieDoesNotExist()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var service = new MoviesService(context);

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }
}
