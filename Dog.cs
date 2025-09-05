namespace MP_KT7_2025;

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public override void SayHello()
    {
        Console.WriteLine($"dog: {Name}");
    }
}
