using System;
using System.Globalization;

public static class HighSchoolSweethearts
{
    public static string DisplaySingleLine(string studentA, string studentB) => $"{studentA,29} \u2661 {studentB,-29}";

    public static string DisplayBanner(string studentA, string studentB)
    {
        return @$"
     ******       ******
   **      **   **      **
 **         ** **         **
**            *            **
**                         **
**     {studentA} +  {studentB}    **
 **                       **
   **                   **
     **               **
       **           **
         **       **
           **   **
             ***
              *
";
    }

    public static string DisplayGermanExchangeStudents(string studentA
      , string studentB, DateTime start, float hours)
    {
      var hoursFormatInfo = new NumberFormatInfo
        { NumberDecimalSeparator = ",", NumberDecimalDigits = 2, NumberGroupSeparator = "." };
      var formattedHours = string.Format(hoursFormatInfo, "{0:N}", hours);
      return $"{studentA} and {studentB} have been dating since {start:dd.MM.yyyy} - that's {formattedHours} hours";
    }
      
}
