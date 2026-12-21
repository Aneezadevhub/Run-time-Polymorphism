using System;

class Animal
{
    // Mathod override
    public virtual void Sound()
    {
        Console.WriteLine("Animals makes different Sound.");
    }

}
class Dog : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Dog Barks");
    }
}
class Cat : Dog
{
    public override void Sound()
    {
        Console.WriteLine("Cat is Barking");
    }
}

class Program
{
    static void Main()
    {
        Animal a = new Dog();
        a.Sound();
        a = new Cat();
        a.Sound();
    }

        
}