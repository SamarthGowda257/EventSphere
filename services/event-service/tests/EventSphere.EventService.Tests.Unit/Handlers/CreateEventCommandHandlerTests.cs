using AutoMapper;
using EventSphere.EventService.Application.Commands;
using EventSphere.EventService.Application.DTOs;
using EventSphere.EventService.Domain.Entities;
using EventSphere.EventService.Domain.Exceptions;
using EventSphere.EventService.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EventSphere.EventService.Tests.Unit.Handlers;

public class CreateEventCommandHandlerTests
{
    private readonly Mock<IEventRepository> _eventsMock;
    private readonly Mock<ICategoryRepository> _categoriesMock;
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<CreateEventCommandHandler>> _loggerMock;
    private readonly CreateEventCommandHandler _handler;

    public CreateEventCommandHandlerTests()
    {
        _eventsMock = new Mock<IEventRepository>();
        _categoriesMock = new Mock<ICategoryRepository>();
        _uowMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<CreateEventCommandHandler>>();

        _handler = new CreateEventCommandHandler(
            _eventsMock.Object,
            _categoriesMock.Object,
            _uowMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateEventAndReturnResponse()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        var organizerId = Guid.NewGuid();
        var request = new CreateEventRequest
        {
            Title = "Test Event", Description = "Desc", CategoryId = categoryId,
            Venue = "Venue", City = "City", Latitude = 0, Longitude = 0,
            StartTime = DateTime.UtcNow.AddDays(1), EndTime = DateTime.UtcNow.AddDays(2),
            Price = 100, Capacity = 50
        };

        var command = new CreateEventCommand(request, organizerId);

        var category = Category.Create(categoryId, "Music", "🎵", "#FFF");
        _categoriesMock.Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        _mapperMock.Setup(x => x.Map<EventResponse>(It.IsAny<Event>()))
            .Returns(new EventResponse
            {
                Id = Guid.NewGuid(), Title = "Test Event", Description = "Desc", CategoryId = categoryId,
                Venue = "Venue", City = "City", Latitude = 0, Longitude = 0,
                StartTime = DateTime.UtcNow, EndTime = DateTime.UtcNow, Price = 100, Capacity = 50, RemainingSeats = 50,
                OrganizerId = organizerId, ImageUrl = null, Status = Domain.Enums.EventStatus.Draft, StatusName = "Draft",
                IsFeatured = false, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
            });

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.CategoryName.Should().Be("Music");

        _eventsMock.Verify(x => x.CreateAsync(It.Is<Event>(e => e.Title == "Test Event"), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidCategory_ShouldThrowNotFoundException()
    {
        // Arrange
        var request = new CreateEventRequest
        {
            Title = "Test", Description = "Desc", CategoryId = Guid.NewGuid(),
            Venue = "Venue", City = "City", Latitude = 0, Longitude = 0,
            StartTime = DateTime.UtcNow.AddDays(1), EndTime = DateTime.UtcNow.AddDays(2),
            Price = 100, Capacity = 50
        };
        var command = new CreateEventCommand(request, Guid.NewGuid());

        _categoriesMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        // Act & Assert
        var action = async () => await _handler.Handle(command, CancellationToken.None);
        await action.Should().ThrowAsync<NotFoundException>();

        _eventsMock.Verify(x => x.CreateAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
        _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
