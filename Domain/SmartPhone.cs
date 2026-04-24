using System;

namespace lesson_12.Domain;

public class SmartPhone : Computer
{
    public int NumberOfSelfies;

    public SmartPhone(int ram, int storage, string keyboard, int selfies)
        : base(ram, storage, keyboard)
    {
        NumberOfSelfies = selfies;
    }

    public void TakeSelfie()
    {
        NumberOfSelfies++;
        Console.WriteLine("Selfie taken. Total: " + NumberOfSelfies);
    }
}
