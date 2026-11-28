using System;

public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        (bool IsNewYork, bool IsFake, string LocalNumber) result = (false, false, "0000");

        var split = phoneNumber.Split("-");

        result.IsNewYork = split[0].Equals("212");
        result.IsFake = split[1].Equals("555");
        result.LocalNumber = split[2];
        
        return result;
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        return phoneNumberInfo.IsFake;
    }
}
