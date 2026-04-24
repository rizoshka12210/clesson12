using System;

namespace lesson_12.Domain;

public class Airplane : Transport
{
    public int Engines;

    public Airplane(string name, int speed, int engines)
        : base(name, speed)
    {
        Engines = engines;
    }
}
