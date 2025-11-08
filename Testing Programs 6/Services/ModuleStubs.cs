namespace Testing_Programs_6.Services;

// Заглушка для всех функций
public class AllStubsProcessor : IArrayProcessor
{
    public string[] ProcessAllFunctions(double[] array, double C)
    {
        return new string[] { "0", "0", "[]" };
    }

    public int CountLessThanC(double[] array, double C) => 0;
    public int SumIntegerPartsAfterLastNegative(double[] array) => 0;
    public double[] TransformArray(double[] array) => Array.Empty<double>();
}

// Заглушка для функций 2 и 3 (функция 1 реальная)
public class StubForFunctions2And3 : IArrayProcessor
{
    private readonly ReferenceArrayProcessor _refProcessor = new();

    public string[] ProcessAllFunctions(double[] array, double C)
    {
        var result1 = _refProcessor.CountLessThanC(array, C);
        return new string[] { result1.ToString(), "[STUB]", "[STUB]" };
    }

    public int CountLessThanC(double[] array, double C) => _refProcessor.CountLessThanC(array, C);
    public int SumIntegerPartsAfterLastNegative(double[] array) => 999;
    public double[] TransformArray(double[] array) => new double[] { -999 };
}

// Заглушка для функции 3 (функции 1-2 реальные)
public class StubForFunction3 : IArrayProcessor
{
    private readonly ReferenceArrayProcessor _refProcessor = new();

    public string[] ProcessAllFunctions(double[] array, double C)
    {
        var result1 = _refProcessor.CountLessThanC(array, C);
        var result2 = _refProcessor.SumIntegerPartsAfterLastNegative(array);
        return new string[] { result1.ToString(), result2.ToString(), "[STUB]" };
    }

    public int CountLessThanC(double[] array, double C) => _refProcessor.CountLessThanC(array, C);
    public int SumIntegerPartsAfterLastNegative(double[] array) => _refProcessor.SumIntegerPartsAfterLastNegative(array);
    public double[] TransformArray(double[] array) => new double[] { -999 };
}