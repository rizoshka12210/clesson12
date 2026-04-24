using System;

namespace lesson_12.Domain;

public class PassengerCar : Car2
{
    public int Passengers;

    public PassengerCar(string name, int speed, int wheels, int passengers)
        : base(name, speed, wheels)
    {
        Passengers = passengers;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine("Passengers: " + Passengers);
    }
}