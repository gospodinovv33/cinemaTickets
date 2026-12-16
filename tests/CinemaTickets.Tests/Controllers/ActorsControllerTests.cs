
using cinemaTickets.Controllers;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CinemaTickets.Tests.Controllers;

public class ActorsControllerTests
{
    [Fact]
    public async Task Details_WhenActorDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var mockService = new Mock<IActorsService>();

        mockService
            .Setup(s => s.GetByIdAsync(
                999,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Actor?)null);

        var controller = new ActorsController(mockService.Object);

        // Act
        var result = await controller.Details(
            999,
            CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_WhenModelStateIsInvalid_ReturnsSameView()
    {
        // Arrange
        var mockService = new Mock<IActorsService>();
        var controller = new ActorsController(mockService.Object);

        var actor = new Actor
        {
            Id = 1,
            FullName = "Test Actor",
            Bio = "Test biography",
            ProfilePictureURL = "actor.jpg"
        };

        controller.ModelState.AddModelError(
            "FullName",
            "Name is required");

        // Act
        var result = await controller.Create(
            actor,
            CancellationToken.None);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(actor, viewResult.Model);
        mockService.Verify(
            s => s.AddAsync(
                It.IsAny<Actor>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
