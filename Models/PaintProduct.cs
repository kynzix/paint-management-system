using System;
using PaintManagementSystem.Enums;
using PaintManagementSystem.Interfaces;

namespace PaintManagementSystem.Models;

public class PaintProduct : IBuyable
{
    public readonly decimal TaxRate;

    public const decimal DefaultDiscount = 0.05m;
    public int ProductId { get; set; }

    public string Name { get; set; }

    public PaintType Type { get; set; }

    public PaintSpecification Specification { get; set; }

    public decimal Price { get; set; }

    public PaintProduct(
        int productId,
        string name,
        PaintType type,
        PaintSpecification specification,
        decimal price)
    {
        ProductId = productId;
        Name = name;
        Type = type;
        Specification = specification;
        Price = price;
        TaxRate = 0.10m;
    }

    public decimal GetFinalPrice()
    {
        decimal discountedPrice = Price * (1 - DefaultDiscount);
        decimal finalPrice = discountedPrice * (1 + TaxRate);

        return finalPrice;
    }

    public decimal GetMaxDiscount(int rate, bool isOverridable)
    {
        decimal requestedDiscount = rate / 100m;

        if (isOverridable && requestedDiscount > DefaultDiscount)
        {
            return requestedDiscount;
        }

        return DefaultDiscount;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Product ID: {ProductId}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Type: {Type}");

        Specification.DisplaySpecification();

        Console.WriteLine($"Original Price: ${Price:F2}");
        Console.WriteLine($"Final Price: ${GetFinalPrice():F2}");
        Console.WriteLine();
    }
}