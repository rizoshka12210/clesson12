using System;

namespace lesson_12.Domain;

public class Car2 : Transport
{
    public int Wheels;

    public Car2(string name, int speed, int wheels)
        : base(name, speed)
    {
        Wheels = wheels;
    }
}