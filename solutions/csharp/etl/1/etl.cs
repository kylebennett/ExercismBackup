using System;
using System.Collections.Generic;

public static class Etl
{
    public static Dictionary<string, int> Transform(Dictionary<int, string[]> old)
    {
        var newPoints = new Dictionary<string, int>();
        
        foreach (var entry in old)
        {
            foreach (var value in entry.Value)
            {
                newPoints.Add(value.ToLower(), entry.Key);
            }
        }

        return newPoints;
    }
}