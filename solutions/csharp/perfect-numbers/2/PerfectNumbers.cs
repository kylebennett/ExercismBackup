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
        
        var aliquot = Enumerable.Range(1, number / 2).Where(n => number % n == 0).Sum();
        
        if (aliquot == number) return Classification.Perfect;
        return aliquot < number ? Classification.Deficient : Classification.Abundant;
    }
}
