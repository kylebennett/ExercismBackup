using System;
using System.Globalization;
using System.Runtime.InteropServices;


public enum Location
{
    NewYork,
    London,
    Paris
}

public enum AlertLevel
{
    Early,
    Standard,
    Late
}

public static class Appointment
{
    private static readonly bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
    
    public static DateTime ShowLocalTime(DateTime dtUtc) => dtUtc.ToLocalTime();

    public static DateTime Schedule(string appointmentDateDescription, Location location) => 
        TimeZoneInfo.ConvertTimeToUtc(DateTime.Parse(appointmentDateDescription),
            TimeZoneInfo.FindSystemTimeZoneById(GetTimeZoneId(location)));
        

    public static DateTime GetAlertTime(DateTime appointment, AlertLevel alertLevel) => alertLevel switch
        {
            AlertLevel.Early => appointment.AddDays(-1),
            AlertLevel.Standard => appointment.AddMinutes(-105),
            AlertLevel.Late => appointment.AddMinutes(-30),
            _ => appointment
        };

    public static bool HasDaylightSavingChanged(DateTime dt, Location location)
    {
        var timeZoneInfo = GetTimeZoneInfo(location);
        var sevenDaysAgo = dt.AddDays(-7);

        return timeZoneInfo.IsDaylightSavingTime(dt) != timeZoneInfo.IsDaylightSavingTime(sevenDaysAgo);
    }

    public static DateTime NormalizeDateTime(string dtStr, Location location)
    {
        var culture = location switch
        {
            Location.NewYork => new CultureInfo("en-US"),
            Location.Paris => new CultureInfo("fr-FR"),
            Location.London=> new CultureInfo("en-GB"),
            _ => new CultureInfo(0)
        };

        var valid = DateTime.TryParse(dtStr, culture, DateTimeStyles.None, out var result);
        return valid ? result : DateTime.MinValue;
    }
    
    private static TimeZoneInfo GetTimeZoneInfo(Location location)
    {
        var timeZoneId = GetTimeZoneId(location);
        return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
    }
    
    private static string GetTimeZoneId(Location location) => location switch
    {
        Location.NewYork => IsWindows ? "Eastern Standard Time" : "America/New_York",
        Location.London => IsWindows ? "GMT Standard Time" : "Europe/London",
        Location.Paris => IsWindows ? "W. Europe Standard Time" : "Europe/Paris",
        _ => throw new ArgumentOutOfRangeException()
    };
}
