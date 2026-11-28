using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class LogParser
{
    public bool IsValidLine(string text) => Regex.IsMatch(text, @"^(?:\[TRC\]|\[DBG\]|\[INF\]|\[WRN\]|\[ERR\]|\[FTL\])");

    public string[] SplitLogLine(string text)
    {
        var pattern = new Regex(@"\<\W{1,3}\>");
        return pattern.Split(text);
    }

    public int CountQuotedPasswords(string lines)
    {
        var pattern = new Regex(@"[""']\s*.*?(?i)p(?-i)a(?i)s(?-i)s(?i)w(?-i)o(?i)r(?-i)d\s*.*?[""']");

        return pattern.Count(lines);
    }

    public string RemoveEndOfLineText(string line)
    {
        var pattern = new Regex(@"end-of-line\d+");
        return pattern.Replace(line, "");
    }

    public string[] ListLinesWithPasswords(string[] lines)
    {
        List<string> passwords = [];
        var pattern = new Regex(@"(?i)password\w+");
        
        foreach (var line in lines)
        {
            var match = pattern.Match(line);
            passwords.Add(match.Success ? $"{match.Value}: {line}" : $"--------: {line}");
        }

        return passwords.ToArray();
    }
}
