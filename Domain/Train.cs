using System;

namespace lesson_12.Domain;

public class Train : Transport
{
    public int Wagons;

    public Train(string name, int speed, int wagons)
        : base(name, speed)
    {
        Wagons = wagons;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine("Wagons: " + Wagons);
    }
}
