// See https://aka.ms/new-console-template for more information
using DependencyInversionPrinciple.After;
using DependencyInversionPrinciple.Before;

Console.WriteLine("Hello, World!");
IMessageInterface email = new EmailService();
IMessageInterface sms = new SMSService();
NotificationAppAfter notificationAppAfter = new NotificationAppAfter(sms);
notificationAppAfter.Send("Hi I am calling sms....");
Console.ReadLine();
