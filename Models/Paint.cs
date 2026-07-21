using System;
using Sample2.Enums;
using Sample2.Interfaces;

namespace Sample2.Models;

public class Paint : IProduct
{
    
    public Paint(PaintType paintType)
    {
        PaintType = PaintType.Unknown
    }

    
    public decimal Price { get; private set; }

    public PaintType PaintType { get; set; }

    public void SetPrice(int value)
    {
        if(value <= 0)
        {
            throw new Exception("Value is invalid")
        }

        Price = value;
    }

    public decimal CalculatePrice()
    {
        return Price;
    }

    string name;
}
