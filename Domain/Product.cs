using System;

namespace lesson_12.Domain;

public class Product
{
    public string? Name;
    public decimal Price;

    public virtual void PrintInfo()
    {
        Console.WriteLine("Name: " + Name + " Price: " + Price);
    }
}
