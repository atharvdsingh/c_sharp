using System;

class Home
{
    public int x;

    public Home(int i)
    {
        x = i;
        Console.WriteLine($"Object {x} created");
    }

    // Destructor
    ~Home()
    {
        Console.WriteLine($"Destructor called for object {x}");
    }
}

class Program
{
    static void Main()
    {
        for (int i = 1; i <= 100000; i++)
        {
            Home obj = new Home(i);

            // Optional: remove reference quickly
            obj = null;

            // Optional: slow down creation a bit to observe output
            if (i % 20000 == 0)
            {
                Console.WriteLine("Requesting garbage collection...");
                GC.Collect();            // Force GC (not recommended in real-world)
                GC.WaitForPendingFinalizers();  // Wait for destructors
            }
        }

        Console.WriteLine("Done. Press Enter to exit.");
        Console.ReadLine();
    }
}
