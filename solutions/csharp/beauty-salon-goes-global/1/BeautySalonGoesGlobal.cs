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
    public static DateTime ShowLocalTime(DateTime dtUtc) => dtUtc.ToLocalTime();

    public static DateTime Schedule(string appointmentDateDescription, Location location)
    {
        var date = DateTime.Parse(appointmentDateDescription);
        if(RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return location switch
            {
                Location.NewYork => TimeZoneInfo.ConvertTimeToUtc(date, TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time")),
                Location.London => TimeZoneInfo.ConvertTimeToUtc(date, TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time")),
                Location.Paris => TimeZoneInfo.ConvertTimeToUtc(date, TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time")),
                _ => date
            };
        }

        return location switch
        {
            Location.NewYork => TimeZoneInfo.ConvertTimeToUtc(date, TimeZoneInfo.FindSystemTimeZoneById("America/New_York")),
            Location.London => TimeZoneInfo.ConvertTimeToUtc(date, TimeZoneInfo.FindSystemTimeZoneById("Europe/London")),
            Location.Paris => TimeZoneInfo.ConvertTimeToUtc(date, TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris")),
            _ => date
        };
    }

    public static DateTime GetAlertTime(DateTime appointment, AlertLevel alertLevel)
    {
        return alertLevel switch
        {
            AlertLevel.Early => appointment.AddDays(-1),
            AlertLevel.Standard => appointment.AddMinutes(-105),
            AlertLevel.Late => appointment.AddMinutes(-30),
            _ => appointment
        };
    }

    public static bool HasDaylightSavingChanged(DateTime dt, Location location)
    {
        return (isDaylightSavings(dt, location) && !isDaylightSavings(dt.AddDays(-7), location)) || 
               (!isDaylightSavings(dt, location) && isDaylightSavings(dt.AddDays(-7), location));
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

    private static bool isDaylightSavings(DateTime dt, Location location)
    {
        if(RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return location switch
            {
                Location.NewYork => TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time").IsDaylightSavingTime(dt),
                Location.London => TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time").IsDaylightSavingTime(dt),
                Location.Paris => TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time").IsDaylightSavingTime(dt),
                _ => false
            };
        }

        return location switch
        {
            Location.NewYork => TimeZoneInfo.FindSystemTimeZoneById("America/New_York").IsDaylightSavingTime(dt),
            Location.London => TimeZoneInfo.FindSystemTimeZoneById("Europe/London").IsDaylightSavingTime(dt),
            Location.Paris => TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris").IsDaylightSavingTime(dt),
            _ => false
        };
    }
}
