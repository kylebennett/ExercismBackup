using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max)
    {
        HashSet<int> uniqueMultiples = new HashSet<int>();
        foreach (var baseValue in multiples)
        {
            if (baseValue == 0) break;
            
            var factor = 1;
            var multiple = 0;
            do
            {
                multiple = baseValue * factor;
                if (multiple < max) uniqueMultiples.Add(multiple);

                factor++;
            } while (multiple < max);

        }

        return uniqueMultiples.Sum();
    }
}