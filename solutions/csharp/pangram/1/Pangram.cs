using System;
using System.Linq;

public static class Pangram
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyz";

    public static bool IsPangram(string input) => Alphabet.All(t => input.ToLower().Contains(t));
}
