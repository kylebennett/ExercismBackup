using System;
using System.Collections.Generic;
using System.Linq;

public static class ProteinTranslation
{
    private static Dictionary<string, string> proteinMap = new()
    {
        { "AUG", "Methionine" },
        {"UUU", "Phenylalanine"},
        {"UUC", "Phenylalanine"},
        {"UUA", "Leucine"},
        {"UUG", "Leucine"},
        {"UCU", "Serine"},
        {"UCC", "Serine"},
        {"UCA", "Serine"},
        {"UCG", "Serine"},
        {"UAU", "Tyrosine"},
        {"UAC", "Tyrosine"},
        {"UGU", "Cysteine"},
        {"UGC", "Cysteine"},
        {"UGG", "Tryptophan"},
        {"UAA", "STOP"},
        {"UAG", "STOP"},
        {"UGA", "STOP"}
    };
    
    public static string[] Proteins(string strand)
    {
        var result = new List<string>();
        var codons = strand.Chunk(3).Select(x => new string(x)).ToList();

        foreach (var codon in codons)
        {
            var protein = proteinMap.GetValueOrDefault(codon);

            if (protein == null)
            {
                continue;
            }

            if (protein == "STOP") break;
            result.Add(protein);
        }

        return result.ToArray();
    }
}