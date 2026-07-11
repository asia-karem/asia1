using System;

class Program
{
    static void Main()
    {
        Console.Write("Small carpets: ");
        int s = Convert.ToInt32(Console.ReadLine());

        Console.Write("Large carpets: ");
        int l = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Cost: ${(s * 25) + (l * 35)}");
        Console.WriteLine($"Tax: ${((s * 25) + (l * 35)) * 0.06}");
        Console.WriteLine($"Total: ${((s * 25) + (l * 35)) * 1.06}");
    }
}