using System;

namespace lesson_12.Domain;

public class Phone : Product
{
    public string? Brand;

    public override void PrintInfo()
    {
        Console.WriteLine("Phone: " + Name + " Brand: " + Brand + " Price: " + Price);
    }
}
