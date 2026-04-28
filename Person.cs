using System;

namespace PrototypePattern
{
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Address Address { get; set; }

        public Person(string name, int age, Address address)
        {
            Name = name;
            Age = age;
            Address = address;
        }

        // Shallow Copy — copies the values, but Address still points to the same object
        public Person ShallowCopy()
        {
            return (Person)this.MemberwiseClone();
        }

        // Deep Copy — clone first, then create a new Address object
        public Person DeepCopy()
        {
            Person clonedPerson = (Person)this.MemberwiseClone();
            clonedPerson.Address = new Address(this.Address.City); // Deep copy the Address
            return clonedPerson;
        }

        public void Display()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, City: {Address.City}");
        }
    }
}