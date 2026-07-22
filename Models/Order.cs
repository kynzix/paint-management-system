using System;
using System.Collections.Generic;
using System.Linq;
using PaintManagementSystem.Enums;

namespace PaintManagementSystem.Models;

public class Order
{
    public DateTime CreatedAt { get; }
    public List<PaintProduct> PaintProducts { get; private set; }


    public Order()
    {
        CreatedAt = DateTime.Now;
        PaintProducts = new List<PaintProduct>();
    }
    public void AddProduct(PaintProduct product)
    {
        PaintProducts.Add(product);
    }
    public void AddProducts(List<PaintProduct> products)
    {
        PaintProducts.AddRange(products);
    }

    public bool ContainsProduct(PaintProduct product)
    {
        return PaintProducts.Contains(product);
    }

    public PaintProduct? FindProductByName(string productName)
    {
        return PaintProducts.Find(product => product.Name == productName);
    }

    public void RemoveProduct(int productId)
    {
        PaintProducts.RemoveAll(product => product.ProductId == productId);
    }

    public PaintProduct? GetMostExpensivePaintProduct()
    {
        return PaintProducts.OrderByDescending(product => product.Price).FirstOrDefault();
    }

    public List<PaintProduct> GetPaintProductsByPriceRange(decimal minPrice,decimal maxPrice)
    {
        return PaintProducts.Where(product =>product.Price > minPrice &&product.Price < maxPrice).ToList();
    }

    public decimal GetTotalPriceByPaintType(PaintType paintType)
    {
        return PaintProducts.Where(product => product.Type == paintType).Sum(product => product.GetFinalPrice());
    }
    public decimal GetTotalPrice()
    {
        decimal totalPrice = 0;

        foreach (PaintProduct product in PaintProducts)
        {
            totalPrice += product.GetFinalPrice();
        }

        return totalPrice;
    }

    public void DisplayOrder()
    {
        Console.WriteLine("Order Details");
        Console.WriteLine($"Number of Products: {PaintProducts.Count}");
        Console.WriteLine("-------------");
        Console.WriteLine($"Created At: {CreatedAt}");
        foreach (PaintProduct product in PaintProducts)
        {
            Console.WriteLine($"Product ID: {product.ProductId}");
            Console.WriteLine($"Product: {product.Name}");
            Console.WriteLine($"Final Price: ${product.GetFinalPrice():F2}");
            Console.WriteLine();
        }
        Console.WriteLine($"Total Price: ${GetTotalPrice():F2}");
        Console.WriteLine();
    }
}