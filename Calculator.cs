namespace MP_KT7_2025;

public static class Calculator
{
    public static double Add(double x, double y)
    {
        return x + y;
    }

    public static double Subtract(double x, double y)
    {
        return x - y;
    }

    public static double Multiply(double x, double y)
    {
        return x * y;
    }

    public static double Divide(double x, double y)
    {
        return x / y; // can throw
    }

    public static double Calc(double x, double y, Func<double, double, double> fn)
    {
        return fn(x, y);
    }
}
