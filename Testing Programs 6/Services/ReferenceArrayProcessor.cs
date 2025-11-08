namespace Testing_Programs_6.Services;

public interface IArrayProcessor
{
    string[] ProcessAllFunctions(double[] array, double C);
    int CountLessThanC(double[] array, double C);
    int SumIntegerPartsAfterLastNegative(double[] array);
    double[] TransformArray(double[] array);
}

public class ReferenceArrayProcessor : IArrayProcessor
{
    public string[] ProcessAllFunctions(double[] array, double C)
    {
        var result1 = CountLessThanC(array, C);
        var result2 = SumIntegerPartsAfterLastNegative(array);
        var result3 = TransformArray(array);

        return new string[]
        {
            result1.ToString(),
            result2.ToString(),
            $"[{string.Join(", ", result3)}]"
        };
    }

    public int CountLessThanC(double[] array, double C)
    {
        int count = 0;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] < C)
            {
                count++;
            }
        }

        return count;
    }

    public int SumIntegerPartsAfterLastNegative(double[] array)
    {
        int lastNegativeIndex = -1;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] < 0)
            {
                lastNegativeIndex = i;
            }
        }

        if (lastNegativeIndex == -1 || lastNegativeIndex == array.Length - 1)
        {
            return 0;
        }

        int sum = 0;
        for (int i = lastNegativeIndex + 1; i < array.Length; i++)
        {
            sum += (int)array[i];
        }

        return sum;
    }

    public double[] TransformArray(double[] array)
    {
        if (array.Length == 0) return array;

        double max = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] > max)
            {
                max = array[i];
            }
        }

        double threshold = max * 0.2;
        List<double> closeToMax = new List<double>();
        List<double> others = new List<double>();

        foreach (double item in array)
        {
            if (Math.Abs(item - max) <= threshold)
            {
                closeToMax.Add(item);
            }
            else
            {
                others.Add(item);
            }
        }

        return closeToMax.Concat(others).ToArray();
    }
}