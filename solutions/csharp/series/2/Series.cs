using System;
using System.Collections.Generic;

public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        ArgumentException.ThrowIfNullOrEmpty(numbers);
        if (sliceLength < 1 || (sliceLength > numbers.Length)) throw new ArgumentException();

        List<string> series = [];
        for (int i = 0; i <= numbers.Length - sliceLength; i++)
        {
            series.Add(numbers.Substring(i, sliceLength));
        }
        return series.ToArray();
    }
}