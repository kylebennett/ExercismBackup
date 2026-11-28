using System;
using System.Linq;

public static class Bob
{
    public static string Response(string statement)
    {
        statement = statement.Trim();
        
        if (String.IsNullOrEmpty(statement))
        {
            return "Fine. Be that way!";
        }

        if (statement.IsYell() && statement.IsQuestion())
        {
            return "Calm down, I know what I'm doing!";
        }
        if (statement.IsQuestion())
        {
            return "Sure.";
        }
        if(statement.IsYell())
        {
            return "Whoa, chill out!";
        }

        return "Whatever.";
    }

    private static bool IsQuestion(this string s) => s.EndsWith('?');

    private static bool IsYell(this string s) => s. ContainsLetters() && s.Equals(s.ToUpper());

    private static bool ContainsLetters(this string s) => s.Any(char.IsLetter);
}