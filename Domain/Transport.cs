using System;

namespace lesson_12.Domain;

public class Transport
{
    public string Name;
    public int Speed;

    public Transport(string name, int speed)
    {
        Name = name;
        Speed = speed;
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine("Transport: " + Name);
        Console.WriteLine("Speed: " + Speed);
    }
}
