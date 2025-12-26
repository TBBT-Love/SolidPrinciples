using System;
using System.Collections.Generic;

public class OrderProcessor
{
    // Violation of SRP: Handles data, business logic, payment, AND notifications.
    // Violation of DIP: Tightly coupled to Console and specific logic.
    public void ProcessOrder(string item, int quantity, string paymentMethod, string customerEmail)
    {
        // 1. Validation Logic
        if (string.IsNullOrEmpty(item) || quantity <= 0)
        {
            Console.WriteLine("Invalid order data.");
            return;
        }

        // 2. Pricing Logic (Violation of OCP: Hardcoded 'if-else' for types)
        double price = 0;
        if (item == "Laptop") price = 1000 * quantity;
        else if (item == "Mouse") price = 50 * quantity;
        else price = 10 * quantity;

        // 3. Payment Logic (Violation of OCP: Adding a new gateway requires code change)
        if (paymentMethod == "CreditCard")
        {
            Console.WriteLine($"Charging ${price} to Credit Card...");
        }
        else if (paymentMethod == "PayPal")
        {
            Console.WriteLine($"Charging ${price} via PayPal...");
        }

        // 4. Persistence Logic (Violation of SRP: Data storage mixed with logic)
        Console.WriteLine($"Saving order for {item} to database...");

        // 5. Notification Logic (Violation of SRP & DIP)
        Console.WriteLine($"Sending email to {customerEmail}: Your order for {item} is confirmed!");
    }
}

// Violation of LSP: Forced inheritance where behavior doesn't match.
public class SpecialOrderProcessor : OrderProcessor
{
    // A 'Special' order shouldn't send emails, but we can't stop it easily 
    // without hacking the base class or throwing exceptions.
}

// Violation of ISP: Fat interface forcing implementations.
public interface IOrderService
{
    void ProcessOrder();
    void RefundOrder(); // What if a 'Read-Only' service doesn't support refunds?
    void GenerateInvoice();
    void ShipItems();
}