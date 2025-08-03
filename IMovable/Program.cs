using System;

// Define the interface
interface IMovable
{
    void Move();
}

// Car class implements IMovable
class Car : IMovable
{
    public void Move()
    {
        Console.WriteLine("Car is moving");
    }
}

// Bicycle class implements IMovable
class Bicycle : IMovable
{
    public void Move()
    {
        Console.WriteLine("Bicycle is moving");
    }
}

class Program
{
    static void Main()
    {
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n--- Movement Menu ---");
            Console.WriteLine("1. Move Car");
            Console.WriteLine("2. Move Bicycle");
            Console.WriteLine("3. Exit");
            Console.Write("Choose an option (1-3): ");

            string choice = Console.ReadLine();

            IMovable movable;

            switch (choice)
            {
                case "1":
                    movable = new Car();
                    movable.Move();
                    break;

                case "2":
                    movable = new Bicycle();
                    movable.Move();
                    break;

                case "3":
                    exit = true;
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                    break;
            }
        }
    }
}
