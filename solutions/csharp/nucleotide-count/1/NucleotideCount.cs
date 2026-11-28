using System;
using System.Collections.Generic;
using System.Linq;

public static class NucleotideCount
{

    private static readonly char[] ValidNucleotides = ['A', 'C', 'G', 'T'];
    public static IDictionary<char, int> Count(string sequence)
    {
        Dictionary<char, int> counts = new Dictionary<char, int>
        {
            {'A', 0},
            {'C', 0},
            {'G', 0},
            {'T', 0}
        };
        
        foreach (var n in sequence.ToCharArray())
        {
            if(ValidNucleotides.Contains(n))
            {
                counts.Increment(n);
            }
            else
            {
                throw new ArgumentException();
            }
        }

        return counts;
    }

    private static void Increment<T>(this IDictionary<T, int> dictionary, T key)
    {
        dictionary.TryGetValue(key, out var currentCount); 
        dictionary[key] = currentCount + 1;
    }
}