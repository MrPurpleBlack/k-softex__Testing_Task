using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Loans_Api.Data;
using Loans_Api.Exceptions;
using Loans_Api.Notifications;
using Loans_Api.Repositories;
using Loans_Api.Services;
using Loans.proto;
using Microsoft.EntityFrameworkCore;
using Moq;
using Template = Loans.proto.Template;
using TemplateEntity = Loans_Api.Data.Template;

namespace Loans.Api.Tests.Services;

public class NotificationsServiceTests
{
    private readonly NotificationsService _service;
    private readonly Mock<INotificationStrategy> _strategy = new();

    private ServerCallContext _serverCallContext = new Mock<ServerCallContext>().Object;

    public NotificationsServiceTests()
    {
        var options = new DbContextOptionsBuilder<LoansDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new LoansDbContext(options);
        _service = new NotificationsService(new NotificationsRepository(db), [_strategy.Object]);

        db.Templates.Add(new TemplateEntity
            {
                Type = NotificationType.Reminder,
                TemplateText = "Test template"
            });
        db.SaveChanges();
    }

    [Fact]
    public async Task GetNotifications_ReturnsNotifications()
    {
        await _service.CreateNotification(
            new CreateNotificationRequest
            {
                CreditNumber = "Test",
                NotificationType = NotificationType.Reminder
            },
            _serverCallContext);

        await _service.CreateNotification(
            new CreateNotificationRequest
            {
                CreditNumber = "Test",
                NotificationType = NotificationType.Reminder
            },
            _serverCallContext);

        var response = await _service.GetNotifications(new GetNotificationsRequest{}, _serverCallContext);

        Assert.Equal(2, response.Notifications.Count);
    }

    [Fact]
    public async Task GetNotifications_WithCreditNumber_ReturnsNotifications()
    {
        await _service.CreateNotification(
            new CreateNotificationRequest
            {
                CreditNumber = "Test",
                NotificationType = NotificationType.Reminder
            },
            _serverCallContext);

        await _service.CreateNotification(
            new CreateNotificationRequest
            {
                CreditNumber = "Test1",
                NotificationType = NotificationType.Reminder
            },
            _serverCallContext);

        var response = await _service.GetNotifications(
            new GetNotificationsRequest
            {
                CreditNumber = "Test"
            },
            _serverCallContext);
        Assert.Single(response.Notifications);
    }

        [Fact]
    public async Task GetNotifications_ReturnsEmpty()
    {
        var response = await _service.GetNotifications(new GetNotificationsRequest{}, _serverCallContext);

        Assert.Empty(response.Notifications);
    }

    [Fact]
    public async Task CreateNotification_CreatesNotification()
    {
        var created = await _service.CreateNotification(
            new CreateNotificationRequest
            {
                CreditNumber = " Test ",
                NotificationType = NotificationType.Reminder
            },
            _serverCallContext);

        var response = await _service.GetNotifications(new GetNotificationsRequest{}, _serverCallContext);

        var notification = Assert.Single(response.Notifications);
        Assert.Equal("Test", notification.CreditNumber);
        Assert.Equal(NotificationType.Reminder, notification.NotificationType);

        _strategy.Verify(
            strategy => strategy.SendAsync("Test", "Test template", It.IsAny<CancellationToken>()),
            Times.Once);

        Assert.Equal(NotificationType.Reminder, created.NotificationType);
        Assert.Equal("Test", created.CreditNumber);
    }

    [Fact]
    public async Task CreateNotification_InvalidArgument()
    {
        var request = new CreateNotificationRequest
        {
            CreditNumber = " ",
            NotificationType = NotificationType.Reminder
        };

        var exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateNotification(request, _serverCallContext));

        Assert.Contains("Credit number is required.", exception.Status.Detail);

        request.CreditNumber = "Test";
        request.NotificationType = NotificationType.Unknown;

        exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateNotification(request, _serverCallContext));

        Assert.Contains("Notification type is required.", exception.Status.Detail);
    }

    [Fact]
    public async Task CreateNotification_TemplateNotFound()
    {
        var request = new CreateNotificationRequest
        {
            CreditNumber = "Test",
            NotificationType = NotificationType.PaymentNotice
        };

        await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.CreateNotification(request, _serverCallContext));

        var response = await _service.GetNotifications(new GetNotificationsRequest{}, _serverCallContext);

        Assert.Empty(response.Notifications);
        _strategy.Verify(
            strategy => strategy.SendAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateNotificationTemplate_UpdatesTemplate()
    {
        var result = await _service.UpdateNotificationTemplate(
            new Template
            {
                Type = NotificationType.Reminder,
                TemplateText = "Updated template"
            },
            _serverCallContext);

        Assert.Equal(NotificationType.Reminder, result.Type);
        Assert.Equal("Updated template", result.TemplateText);
    }

    [Fact]
    public async Task UpdateNotificationTemplate_InvalidArgument()
    {
        var request = new Template
        {
            Type = NotificationType.Unknown,
            TemplateText = "Test template"
        };

        var exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.UpdateNotificationTemplate(request, _serverCallContext));

        Assert.Contains("Notification type is required.", exception.Status.Detail);

        request.Type = NotificationType.Reminder;
        request.TemplateText = " ";

        exception = await Assert.ThrowsAsync<InvalidArgumentException>(
            () => _service.UpdateNotificationTemplate(request, _serverCallContext));

        Assert.Contains("Template text is required.", exception.Status.Detail);
    }
}
