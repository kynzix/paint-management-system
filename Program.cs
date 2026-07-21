using System;
using PaintManagementSystem.Enums;
using PaintManagementSystem.Models;

namespace PaintManagementSystem;

public class Program
{
    public static void Main(string[] args)
    {
        PaintSpecification specification =
            new PaintSpecification("White", 10);

        PaintProduct product =
            new PaintProduct(
                "Premium Base Coat",
                PaintType.BaseCoat,
                specification,
                100m
            );

        Console.WriteLine("Available Product");
        Console.WriteLine("-----------------");

        product.DisplayInfo();
    }
}
