namespace MP_KT7_2025;

public interface IConverter<in T, out U>
{
    public U Convert(T value);
}
