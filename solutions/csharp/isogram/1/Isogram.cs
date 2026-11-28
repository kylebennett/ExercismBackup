using System;
using System.Linq;

public static class Isogram
{
    public static bool IsIsogram(string word)
    {
        if (string.IsNullOrEmpty(word)) return true;
        var normalisedWord = word.Replace(" ", "").Replace("-", "").ToLower();
        return normalisedWord.GroupBy(c => c).Select(c => new { Char = c.Key, Count = c.Count() }).Max(c => c.Count) <= 1;
    }
}
