using System;
using System.Collections.Generic;
using System.Linq;

public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        IEnumerable<(int a, int b, int c)> result = [];
        
        for (int i = 1; i < sum; i++)
        {
            for (int j = i + 1; j < sum; j++)
            {
                for (int k = j + 1; k < sum; k++)
                {
                    if (IsPythagoreanTriple(i, j, k) && i + j + k == sum)
                    {
                        result = result.Append((i, j, k));
                    }
                }
            }
        }

        return result;
    }

    private static bool IsPythagoreanTriple(int a, int b, int c) => Math.Pow(a, 2) + Math.Pow(b, 2) == Math.Pow(c, 2);
}