using System;
using System.Collections.Generic;
using System.Security.Cryptography;

public class Robot
{
    private static HashSet<string> uniqueNames = [];
    private string _name;

    public string Name => _name ??= GenerateUniqueName();

    public void Reset() => _name = null;

    private static string GenerateUniqueName()
    {
        string newName;

        do
        {
            newName = GenerateRandomString();
        } while (!uniqueNames.Add(newName));

        return newName;
    }

    private static string GenerateRandomString() =>
        $"{(char)RandomNumberGenerator.GetInt32('A', 'Z' + 1)}{(char)RandomNumberGenerator.GetInt32('A', 'Z' + 1)}{RandomNumberGenerator.GetInt32(0, 10)}{RandomNumberGenerator.GetInt32(0, 10)}{RandomNumberGenerator.GetInt32(0, 10)}";
}