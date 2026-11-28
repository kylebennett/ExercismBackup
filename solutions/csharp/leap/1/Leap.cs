using System;

public static class Leap
{
    public static bool Year_isLeapYear(int year) => year % 4 == 0 || year % 400 == 0;
}