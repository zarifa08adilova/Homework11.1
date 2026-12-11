class Program
{
    class Animal
    {
        public string Name { get; set; }

        public Animal(string name)
        {
            Name = name;
        }

        public virtual void Speak()
        {
            Console.WriteLine(Name + " makes a sound");
        }

        public override string ToString() => $@"Animal: {Name}";
    }

    //Single inheritance
    class Dog : Animal
    {
        public Dog(string name) : base(name)
        {
        }

        public override void Speak()
        {
            Console.WriteLine(Name + " barks");
        }
    }

    //Multilevel inheritance
    class Puppy : Dog
    {
        public Puppy(string name) : base(name)
        {
        }

        public void Play()
        {
            Console.WriteLine(Name + " is playing");
        }
    }

    //Hierarchical inheritance
    class Cat : Animal
    {
        public Cat(string name) : base(name)
        {
        }

        public override void Speak()
        {
            Console.WriteLine(Name + " meows");
        }
    }

    //Multiple inheritance
    interface IFlyable
    {
        void Fly();
    }

    interface ISwimmable
    {
        void Swim();
    }

    //Hybrid inheritance
    class Duck : Animal, IFlyable, ISwimmable
    {
        public Duck(string name) : base(name)
        {
        }

        public override void Speak()
        {
            Console.WriteLine(Name + " quacks");
        }

        public void Fly()
        {
            Console.WriteLine(Name + " is flying");
        }

        public void Swim()
        {
            Console.WriteLine(Name + " is swimming");
        }
    }

    static void Main()
    {
        Dog dog = new Dog("Wendy");
        dog.Speak();

        Puppy puppy = new Puppy("Zafir");
        puppy.Speak();
        puppy.Play();

        Cat cat = new Cat("Meredith");
        cat.Speak();

        Duck duck = new Duck("Donald");
        duck.Speak();
        duck.Fly();
        duck.Swim();

        Console.WriteLine(duck);
    }
}