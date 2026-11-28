using System;
using System.Text.RegularExpressions;

public class PhoneNumber
{
    public static string Clean(string phoneNumber)
    {
        if (phoneNumber.StartsWith('+')) phoneNumber = phoneNumber[2..];
        if (phoneNumber.StartsWith('1')) phoneNumber = phoneNumber[1..];
        
        phoneNumber = Regex.Replace(phoneNumber, "[^0-9]", "");
        if (phoneNumber.StartsWith('0') || phoneNumber.StartsWith('1')) throw new ArgumentException();
        if (phoneNumber[3] == '0' || phoneNumber[3] == '1') throw new ArgumentException();
        if (phoneNumber.Length != 10) throw new ArgumentException();
        
        return phoneNumber;
    }
}