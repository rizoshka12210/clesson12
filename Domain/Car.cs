using System;

namespace lesson_12.Domain;

public class Car : Product
{
    public string? Model;

    public override void PrintInfo()
    {
        Console.WriteLine("Car: " + Name + " Model: " + Model + " Price: " + Price);
    }
}
