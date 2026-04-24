using System;

namespace lesson_12.Domain;

public class Computer
{
    public int Ram;
    public int Storage;
    public string Keyboard;

    public Computer(int ram, int storage, string keyboard)
    {
        Ram = ram;
        Storage = storage;
        Keyboard = keyboard;
    }

    public void AddRam(int value)
    {
        Ram += value;
    }

    public void AddStorage(int value)
    {
        Storage += value;
    }

    public void PrintInfo()
    {
        Console.WriteLine("RAM: " + Ram);
        Console.WriteLine("Storage: " + Storage);
        Console.WriteLine("Keyboard: " + Keyboard);
    }
}
