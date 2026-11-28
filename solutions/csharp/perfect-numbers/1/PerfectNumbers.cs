using System;
using System.Collections.Generic;
using System.Linq;

public enum Classification
{
    Perfect,
    Abundant,
    Deficient
}

public static class PerfectNumbers
{
    public static Classification Classify(int number)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(number, 1);
        if(number == 1) return Classification.Deficient;
        
        var aliquot = GetFactors(number).Sum();
        if (aliquot == number) return Classification.Perfect;
        return aliquot < number ? Classification.Deficient : Classification.Abundant;
    }

    private static IEnumerable<int> GetFactors(int number)
    {
        List<int> factors = new List<int>();
        for (int i = 1; i < Math.Sqrt(number); i++)
        {
            if (number % i != 0 || i == number)
            {
                continue;
            }

            factors.Add(i);
            if (i != number / i && (number / i) != number)
            {
                factors.Add(number / i);
            }
        }

        return factors;
    }
}
