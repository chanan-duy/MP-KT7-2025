using System.Collections;

namespace MP_KT7_2025;

public static class MainLogic
{
    private delegate U Convert<in T, out U>(T value);

    private static IEnumerable<U> RunConverter<T, U>(IEnumerable<T> enumerable, Convert<T, U> convert)
    {
        return enumerable.Select(x => convert(x));
    }

    private static void PrettyPrintList(IEnumerable enumerable)
    {
        foreach (var x in enumerable)
        {
            Console.Write($"{x} ");
        }

        Console.Write(Environment.NewLine);
    }

    private static void RunConverterLogic()
    {
        var stringToIntConverter = new StringToIntConverter();
        var objToStringConverter = new ObjectToStringConverter();

        string[] petIds = ["10", "20", "-12345"];
        var petIdsConverted = RunConverter(petIds, stringToIntConverter.Convert).ToList();

        PrettyPrintList(petIds);
        PrettyPrintList(petIdsConverted);

        object[] someObjects = [42, 3.14, new List<int>(), "asd"];
        var someObjectsConverted = RunConverter(someObjects, objToStringConverter.Convert).ToList();

        PrettyPrintList(someObjects);
        PrettyPrintList(someObjectsConverted);
    }

    private static void AnimalLogic(IEnumerable<Animal> animals, Action<Animal> callback)
    {
        foreach (var animal in animals)
        {
            callback(animal);
        }
    }

    private static void RunAnimalsLogic()
    {
        Animal[] animals = [new Dog("d1"), new Dog("d2"), new Cat("c1")];

        AnimalLogic(animals, animal => animal.SayHello());
    }

    private static void RunCalculatorLogic()
    {
        Console.WriteLine(Calculator.Calc(2, 12, Calculator.Add));
        Console.WriteLine(Calculator.Calc(2, 12, Calculator.Subtract));
        Console.WriteLine(Calculator.Calc(2, 12, Calculator.Multiply));
        Console.WriteLine(Calculator.Calc(2, 0, Calculator.Divide));
    }

    public static void RunLogic()
    {
        RunConverterLogic();
        Console.Write(Environment.NewLine);
        RunAnimalsLogic();
        Console.Write(Environment.NewLine);
        RunCalculatorLogic();
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        MainLogic.RunLogic();
    }
}
