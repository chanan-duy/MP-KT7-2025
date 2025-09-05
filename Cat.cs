namespace MP_KT7_2025;

public class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public override void SayHello()
    {
        Console.WriteLine($"cat: {Name}");
    }
}
