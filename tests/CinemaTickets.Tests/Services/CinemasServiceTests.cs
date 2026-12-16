
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using CinemaTickets.Tests.Helpers;
using Xunit;

namespace CinemaTickets.Tests.Services;

public class CinemasServiceTests
{
    [Fact]
    public async Task GetAllAsync_ShouldReturnAllCinemas()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        context.Cinemas.AddRange(
            new Cinema { Name = "Cinema One", Logo = "1.jpg", Description = "Description 1" },
            new Cinema { Name = "Cinema Two", Logo = "2.jpg", Description = "Description 2" });

        await context.SaveChangesAsync();

        var service = new CinemasService(context);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCinema_WhenCinemaExists()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var cinema = new Cinema
        {
            Name = "Test Cinema",
            Logo = "test.jpg",
            Description = "Test Description"
        };

        context.Cinemas.Add(cinema);
        await context.SaveChangesAsync();

        var service = new CinemasService(context);

        var result = await service.GetByIdAsync(cinema.Id);

        Assert.NotNull(result);
        Assert.Equal("Test Cinema", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenCinemaDoesNotExist()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var service = new CinemasService(context);

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ShouldAddCinema()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var service = new CinemasService(context);

        var cinema = new Cinema
        {
            Name = "New Cinema",
            Logo = "new.jpg",
            Description = "New Description"
        };

        await service.AddAsync(cinema);

        Assert.NotNull(await context.Cinemas.FindAsync(cinema.Id));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateCinema()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var cinema = new Cinema
        {
            Name = "Old Cinema",
            Logo = "old.jpg",
            Description = "Old Description"
        };

        context.Cinemas.Add(cinema);
        await context.SaveChangesAsync();

        var service = new CinemasService(context);

        var updatedCinema = new Cinema
        {
            Id = cinema.Id,
            Name = "Updated Cinema",
            Logo = "updated.jpg",
            Description = "Updated Description"
        };

        await service.UpdateAsync(cinema.Id, updatedCinema);

        var result = await context.Cinemas.FindAsync(cinema.Id);

        Assert.NotNull(result);
        Assert.Equal("Updated Cinema", result.Name);
        Assert.Equal("Updated Description", result.Description);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenCinemaDoesNotExist()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var service = new CinemasService(context);

        var cinema = new Cinema
        {
            Name = "Test Cinema",
            Logo = "test.jpg",
            Description = "Test Description"
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.UpdateAsync(999, cinema));
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteCinema()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var cinema = new Cinema
        {
            Name = "Test Cinema",
            Logo = "test.jpg",
            Description = "Test Description"
        };

        context.Cinemas.Add(cinema);
        await context.SaveChangesAsync();

        var service = new CinemasService(context);

        await service.DeleteAsync(cinema.Id);

        Assert.Null(await context.Cinemas.FindAsync(cinema.Id));
    }

    [Fact]
    public async Task DeleteAsync_ShouldNotThrow_WhenCinemaDoesNotExist()
    {
        using var factory = new TestDbContextFactory();
        using var context = factory.CreateContext();

        var service = new CinemasService(context);

        await service.DeleteAsync(999);

        Assert.Empty(context.Cinemas);
    }
}
