using System;
using System.Collections.Generic;
using PaintManagementSystem.Enums;
using PaintManagementSystem.Models;

namespace PaintManagementSystem;

public class Program
{
    public static void Main(string[] args)
    {
        PaintSpecification baseCoatSpecification = new PaintSpecification("White", 10);
        PaintSpecification glossySpecification = new PaintSpecification("Blue", 4);
        PaintSpecification matteSpecification = new PaintSpecification("Grey", 15);

        PaintProduct baseCoat = new PaintProduct(1, "Premium Base Coat", PaintType.BaseCoat, baseCoatSpecification, 100m);
        PaintProduct glossyPaint = new PaintProduct(2, "Ocean Gloss Paint", PaintType.Glossy, glossySpecification, 75m);
        PaintProduct mattePaint = new PaintProduct(3, "Interior Matte Paint", PaintType.Matte, matteSpecification, 120m);

        Console.WriteLine("Available Products");
        Console.WriteLine("==================");
        Console.WriteLine();

        baseCoat.DisplayInfo();
        glossyPaint.DisplayInfo();
        mattePaint.DisplayInfo();

        Order order = new Order();

        order.AddProduct(baseCoat);

        List<PaintProduct> moreProducts = new List<PaintProduct>
        {
            glossyPaint,
            mattePaint
        };

        Console.WriteLine($"Contains matte paint before adding: {order.ContainsProduct(mattePaint)}");

        order.AddProducts(moreProducts);

        Console.WriteLine($"Contains matte paint after adding: {order.ContainsProduct(mattePaint)}");
        Console.WriteLine();

        PaintProduct? foundProduct = order.FindProductByName("Ocean Gloss Paint");

        if (foundProduct != null)
        {
            Console.WriteLine($"Found product: {foundProduct.Name}");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }

        PaintProduct? missingProduct = order.FindProductByName("Red Paint");

        if (missingProduct != null)
        {
            Console.WriteLine($"Found product: {missingProduct.Name}");
        }
        else
        {
            Console.WriteLine("Red Paint was not found.");
        }

        Console.WriteLine();

        PaintProduct? mostExpensiveProduct = order.GetMostExpensivePaintProduct();

        if (mostExpensiveProduct != null)
        {
            Console.WriteLine($"Most expensive product: {mostExpensiveProduct.Name}, Price: ${mostExpensiveProduct.Price:F2}");
        }
        else
        {
            Console.WriteLine("The order has no products.");
        }

        Console.WriteLine();
        Console.WriteLine("Products priced between $80 and $130:");

        List<PaintProduct> productsInPriceRange = order.GetPaintProductsByPriceRange(80m, 130m);

        foreach (PaintProduct product in productsInPriceRange)
        {
            Console.WriteLine($"{product.Name}: ${product.Price:F2}");
        }

        Console.WriteLine();
        Console.WriteLine($"Base coat total: ${order.GetTotalPriceByPaintType(PaintType.BaseCoat):F2}");
        Console.WriteLine($"Glossy paint total: ${order.GetTotalPriceByPaintType(PaintType.Glossy):F2}");
        Console.WriteLine($"Matte paint total: ${order.GetTotalPriceByPaintType(PaintType.Matte):F2}");

        Console.WriteLine();
        Console.WriteLine("Order before removing a product:");
        order.DisplayOrder();

        Console.WriteLine("Removing product ID 2...");
        order.RemoveProduct(2);

        Console.WriteLine();
        Console.WriteLine("Order after removing product ID 2:");
        order.DisplayOrder();

        Order secondOrder = new Order();
        secondOrder.AddProduct(glossyPaint);

        User user = new User("Test User");
        user.AddOrder(order);
        user.AddOrder(secondOrder);

        Payment firstPayment = new Payment(1, order, PaymentStatus.Success, PaymentMethod.CreditCard);
        Payment secondPayment = new Payment(2, secondOrder, PaymentStatus.Pending, PaymentMethod.BankTransfer);

        user.AddPayment(firstPayment);
        user.AddPayment(secondPayment);

        Console.WriteLine("Payment Records");
        Console.WriteLine("===============");

        firstPayment.DisplayPayment();
        secondPayment.DisplayPayment();

        Order? mostExpensiveOrder = user.GetMostExpensiveOrder();

        if (mostExpensiveOrder != null)
        {
            Console.WriteLine($"Most expensive order amount: ${mostExpensiveOrder.GetTotalPrice():F2}");
        }
        else
        {
            Console.WriteLine("No order records were found.");
        }

        Order? latestOrder = user.GetLatestOrder();

        if (latestOrder != null)
        {
            Console.WriteLine($"Latest order amount: ${latestOrder.GetTotalPrice():F2}");
        }
        else
        {
            Console.WriteLine("No latest order was found.");
        }

        Payment? lowestPayment = user.GetLowestPayment();

        if (lowestPayment != null)
        {
            Console.WriteLine($"Lowest payment amount: ${lowestPayment.PaymentAmount:F2}");
        }
        else
        {
            Console.WriteLine("No payment records were found.");
        }

        Payment? latestPayment = user.GetLatestPayment();

        if (latestPayment != null)
        {
            Console.WriteLine($"Latest payment ID: {latestPayment.PaymentId}");
        }
        else
        {
            Console.WriteLine("No latest payment was found.");
        }

        List<Payment> paymentsGreaterThanTen = user.GetPaymentsGreaterThanTen();

        Console.WriteLine($"Number of payments greater than $10: {paymentsGreaterThanTen.Count}");
    }
}