using System;

public static class Hamming
{
    public static int Distance(string firstStrand, string secondStrand)
    {
        var hamming = 0;

        if (string.IsNullOrEmpty(firstStrand) && string.IsNullOrEmpty(secondStrand)) return hamming;
        
        if (string.IsNullOrEmpty(firstStrand) 
            || string.IsNullOrEmpty(secondStrand)
            || firstStrand.Length != secondStrand.Length) throw new ArgumentException();

        var first = firstStrand.ToCharArray();
        var second = secondStrand.ToCharArray();

        for (var i = 0; i < firstStrand.Length; i++)
        {
            if (first[i] != second[i]) hamming++;
        }
        
        return hamming;
    }
}