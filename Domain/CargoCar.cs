using System;

namespace lesson_12.Domain;

using System;

public class CargoCar : Car2
{
    public int CargoWeight;

    public CargoCar(string name, int speed, int wheels, int cargoWeight)
        : base(name, speed, wheels)
    {
        CargoWeight = cargoWeight;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine("Cargo weight: " + CargoWeight);
    }
}