using System;

namespace lesson_12.Domain;

using System;

public class PassengerPlane : Airplane
{
    public int Passengers;

    public PassengerPlane(string name, int speed, int engines, int passengers)
        : base(name, speed, engines)
    {
        Passengers = passengers;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine("Passengers: " + Passengers);
    }
}
