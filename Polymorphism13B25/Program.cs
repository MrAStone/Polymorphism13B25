using System.Threading.Channels;

namespace Polymorphism13B25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal animal = new Animal();
            animal.MakeSound();
            Dog dog = new Dog();
            dog.MakeSound();
            JackRussel jackRussel = new JackRussel();
            jackRussel.MakeSound();
        }
    }
    class Animal
    {
        public virtual void MakeSound()
        {
            Console.WriteLine("Generic animal sound");
        }
    }
    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Woof!");
        }
    }
    class JackRussel : Dog
    {
        public override void MakeSound()
        {
            Console.WriteLine("Yap!");
        }
    }
}
