using System;
using PaintManagementSystem.Enums;

namespace PaintManagementSystem.Models;

public class Payment
{
    public int PaymentId { get; }

    public Order Order { get; }

    public PaymentStatus PaymentStatus { get; set; }

    public decimal PaymentAmount { get; }

    public PaymentMethod PaymentMethod { get; }

    public DateTime CreatedAt { get; }

    public Payment(
        int paymentId,
        Order order,
        PaymentStatus paymentStatus,
        PaymentMethod paymentMethod)
    {
        PaymentId = paymentId;
        Order = order;
        PaymentStatus = paymentStatus;
        PaymentMethod = paymentMethod;
        PaymentAmount = order.GetTotalPrice();
        CreatedAt = DateTime.Now;
    }

    public void DisplayPayment()
    {
        Console.WriteLine($"Payment ID: {PaymentId}");
        Console.WriteLine($"Status: {PaymentStatus}");
        Console.WriteLine($"Method: {PaymentMethod}");
        Console.WriteLine($"Amount: ${PaymentAmount:F2}");
        Console.WriteLine($"Created At: {CreatedAt}");
        Console.WriteLine();
    }
}