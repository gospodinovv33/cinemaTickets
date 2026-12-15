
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
            new Cinema { Name = "Cinema One", Description = "First", Logo = "one.jpg" },
            new Cinema { Name = "Cinema Two", Description = "Second", Logo = "two.jpg" });

        await context.SaveChangesAsync();

        var service = new CinemasService(context);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count());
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
}
