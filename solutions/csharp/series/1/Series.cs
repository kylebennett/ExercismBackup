using System;
using System.Collections.Generic;

public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        ArgumentException.ThrowIfNullOrEmpty(numbers);
        if (sliceLength < 1 || (sliceLength > numbers.Length)) throw new ArgumentException();

        List<string> series = [];
        for(var i = 0; i < numbers.Length; i++)
        {
            var slice = "";
            if (i + sliceLength >= numbers.Length + 1)
            {
                continue;
            }

            for (var j = 0; j < sliceLength; j++)
            {
                slice += numbers[i + j];
            }
            series.Add(slice);


        }
        return series.ToArray();
    }
}