using System.Net.Http.Headers;

namespace AbstractAnimalClass
{
    abstract class Animal
    {
        // Property
        public abstract string Name { get; set; }
        // Methods
        public abstract string Describe();
        public string whatAmI()
        {
            return "I am an animal";
        }
    }
    class Cat : Animal
    {
        public override string Name { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }
        public override string Describe()
        {
            return "I am a " + Breed + ", my name is " + Name + ". I am " + Age + " years old."; 
        }
        public Cat()
        {
            Name = "";
            Breed = "";
            Age = 0;
        }
        public Cat(string Name, string Breed, int Age)
        {
            this.Name = Name;
            this.Breed = Breed;
            this.Age = Age;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Cat catOne = new Cat();
            catOne.Name = "Mr. Whiskers";
            catOne.Breed = "Persian";
            catOne.Age = 7;
            Cat catTwo = new Cat("Mrs. Whiskers", "Sphynx", 11);
            Console.WriteLine(catOne.whatAmI());
            Console.WriteLine(catOne.Describe());
            Console.WriteLine();
            Console.WriteLine(catTwo.whatAmI());
            Console.WriteLine(catTwo.Describe());
        }
    }
}
