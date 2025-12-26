// See https://aka.ms/new-console-template for more information
using SolidPrinciple;

Console.WriteLine("Hello, World!");

INotificationFactory factory = new NotificationFactory();
NotificationService notificationService = new NotificationService(factory);
notificationService.Send("SMS", "SMS Sent");
notificationService.Send("Push", "Push Sent");
Console.ReadLine();
