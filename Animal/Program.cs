using System;

// Base class
class Animal
{
    // Virtual method to allow overriding in derived classes
    public virtual void MakeSound()
    {
        Console.WriteLine("Some generic sound\n");
    }
}

// Derived class Dog
class Dog : Animal
{
    // Override method
    public override void MakeSound()
    {
        Console.WriteLine("Bark\n");
    }
}

// Derived class Cat
class Cat : Animal
{
    // Override method
    public override void MakeSound()
    {
        Console.WriteLine("Meow\n");
    }
}

class Program
{
    static void Main()
    {

        // Call MakeSound() method on each instance
        while (true)
        {
            Console.WriteLine("Choose Animal:");
            Console.WriteLine("1. Animal");
            Console.WriteLine("2. Dog");
            Console.WriteLine("3. Cat");
            Console.WriteLine("0. Exit");

            string choice = Console.ReadLine()!;

            Animal? selectedAnimal = null;


            switch (choice)
            {
                case "1":
                    selectedAnimal = new Animal();
                    break;
                case "2":
                    selectedAnimal = new Dog();
                    break;
                case "3":
                    selectedAnimal = new Cat();
                    break;
                case "0":
                    Console.WriteLine("Goodbye!");
                    return; // Exit program
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    continue; // Skip to next loop iteration
            }

            // Call MakeSound() for the chosen animal
            selectedAnimal.MakeSound();
        }
        
    }
}
