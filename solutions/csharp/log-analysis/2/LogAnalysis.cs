using System;

public static class LogAnalysis 
{
    public static string SubstringAfter(this string str, string after) => str.Split(after)[1];
    
    public static string SubstringBetween(this string str, string after, string before) => str.Split(before)[0].SubstringAfter(after);
    
    public static string Message(this string str) => str.SubstringAfter(": ");
    
    public static string LogLevel(this string str) => str.SubstringBetween("[", "]");
}