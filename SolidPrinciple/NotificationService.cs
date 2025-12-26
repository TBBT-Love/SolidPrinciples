using SolidPrinciple;
using System;

public class NotificationService
{
    private readonly Validator _validator;
    private readonly Logger _logger;
    private readonly INotificationFactory _notificationFactory;

    public NotificationService(INotificationFactory notificationFactory)
    {
        _validator = new Validator();
        _logger = new Logger();
        _notificationFactory = notificationFactory;
    }
    public void Send(string type, string message)
    {
        // Validation logic
        if (!_validator.IsValid(message))
        {
            _logger.Log("Message cannot be empty!");
            return;
        }
        
        // Business logic + infrastructure logic mixed
        INotification notification = _notificationFactory.Create(type);

        notification.sendMessage(message);

        // Logging responsibility
        _logger.Log("Notification sent successfully");
    }
}
