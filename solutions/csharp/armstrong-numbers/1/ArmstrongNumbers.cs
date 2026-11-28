using System;
using System.Linq;
using System.Text.RegularExpressions;

public static class ArmstrongNumbers
{
    public static bool IsArmstrongNumber(int number)
    {
        var numberString = number.ToString();
        var armstrongNumber = numberString.Sum(n => Math.Pow(char.GetNumericValue(n), (double)numberString.Length));

        return (int)armstrongNumber == number;
    }
    
}