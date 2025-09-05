namespace MP_KT7_2025;

public abstract class Animal
{
    public string Name { get; set; }
    public abstract void SayHello();

    protected Animal(string name)
    {
        Name = name;
    }
}
