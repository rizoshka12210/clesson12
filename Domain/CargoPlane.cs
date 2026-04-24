using System;

namespace lesson_12.Domain;

using System;

public class CargoPlane : Airplane
{
    public int CargoWeight;

    public CargoPlane(string name, int speed, int engines, int cargoWeight)
        : base(name, speed, engines)
    {
        CargoWeight = cargoWeight;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine("Cargo weight: " + CargoWeight);
    }
}
