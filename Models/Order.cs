using System;

namespace PaintManagementSystem.Models;

public class Order
{
    public DateTime CreatedAt { get; }

    public PaintProduct Product { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; }

    public Order(PaintProduct paintProduct, int quantity)
    {
        Product = paintProduct;
        Quantity = quantity;
        CreatedAt = DateTime.Now;
        TotalPrice = GetTotalPrice();
    }

    public decimal GetTotalPrice()
    {
        return Product.GetFinalPrice() * Quantity;
    }

    public void DisplayOrder()
    {
        Console.WriteLine("Order Details");
        Console.WriteLine("-------------");
        Console.WriteLine($"Created At: {CreatedAt}");
        Console.WriteLine($"Product: {Product.Name}");
        Console.WriteLine($"Quantity: {Quantity}");
        Console.WriteLine($"Unit Price: ${Product.GetFinalPrice():F2}");
        Console.WriteLine($"Total Price: ${TotalPrice:F2}");
        Console.WriteLine();
    }
}