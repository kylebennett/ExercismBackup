using System;
using System.Linq.Expressions;

public static class RnaTranscription
{
    public static string ToRna(string strand)
    {
        var rna = "";

        foreach (var c in strand)
        {
            switch (c)
            {
                case 'G': rna += "C";
                    break;
                case 'C': rna += "G";
                    break;
                case 'T': rna += "A";
                    break;
                case 'A': rna += "U";
                    break;
            }            
        }

        return rna;
    }
}