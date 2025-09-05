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

    public static void RunLogic()
    {
        RunConverterLogic();
        Console.Write(Environment.NewLine);
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        MainLogic.RunLogic();
    }
}
