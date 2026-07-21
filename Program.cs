using System;
using PaintManagementSystem.Enums;
using PaintManagementSystem.Models;

namespace PaintManagementSystem;

public class Program
{
    public static void Main(string[] args)
    {
        PaintSpecification baseCoatSpecification =
            new PaintSpecification("White", 10);

        PaintSpecification glossySpecification =
            new PaintSpecification("Blue", 4);

        PaintSpecification matteSpecification =
            new PaintSpecification("Grey", 15);

        PaintProduct baseCoat =
            new PaintProduct(
                "Premium Base Coat",
                PaintType.BaseCoat,
                baseCoatSpecification,
                100m
            );

        PaintProduct glossyPaint =
            new PaintProduct(
                "Ocean Gloss Paint",
                PaintType.Glossy,
                glossySpecification,
                75m
            );

        PaintProduct mattePaint =
            new PaintProduct(
                "Interior Matte Paint",
                PaintType.Matte,
                matteSpecification,
                120m
            );

        Console.WriteLine("Available Products");
        Console.WriteLine("==================");
        Console.WriteLine();

        baseCoat.DisplayInfo();
        glossyPaint.DisplayInfo();
        mattePaint.DisplayInfo();

        Order order = new Order(baseCoat, 2);

        order.DisplayOrder();
    }
}