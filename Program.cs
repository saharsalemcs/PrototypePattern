using System;

namespace PrototypePattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ── Shallow Copy Demo ──────────────────────────────

            Person original = new Person("Alice", 25, new Address("New York"));
            Person shallow = original.ShallowCopy();

            Console.Write("Original Person => ");
            original.Display();
            Console.Write("Shallow Copy Person => ");
            shallow.Display();

            // Changing the original's city also affects the shallow copy
            // because both share the same Address object
            original.Name = "Bob";
            original.Address.City = "Los Angeles";

            Console.WriteLine("\nAfter modifying the original:");
            Console.Write("Original Person => ");
            original.Display();
            Console.Write("Shallow Copy Person => ");
            shallow.Display();

            // ── Deep Copy Demo ─────────────────────────────────

            Console.WriteLine();

            original = new Person("Alice", 25, new Address("New York"));
            Person deep = original.DeepCopy();
            Console.Write("Original Person => ");
            original.Display();
            Console.Write("Deep Copy Person => ");
            deep.Display();

            // Changing the original does NOT affect the deep copy
            // because deep copy has its own separate Address object
            original.Name = "Bob";
            original.Address.City = "Los Angeles";

            Console.WriteLine("\nAfter modifying the original:");
            Console.Write("Original Person => ");
            original.Display();
            Console.Write("Deep Copy Person => ");
            deep.Display();

            Console.WriteLine("\n==================================");
            Console.WriteLine("the Name field doesn't change because it is 'string' and string is immutable in C#");
            Console.WriteLine("==================================\n");
            Console.WriteLine();


        }
    }
}