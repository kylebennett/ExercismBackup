using System;
using System.Collections.Generic;
using System.Linq;

public static class NucleotideCount
{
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
            if (counts.TryGetValue(n, out var value)) counts[n] = ++value;
            else throw new ArgumentException();
        }

        return counts;
    }
}