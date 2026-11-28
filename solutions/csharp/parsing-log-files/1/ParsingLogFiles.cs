using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public partial class LogParser
{
    public bool IsValidLine(string text) => ValidLogLine().IsMatch(text);

    public string[] SplitLogLine(string text) => SplitLogLine().Split(text);

    public int CountQuotedPasswords(string lines) => QuotedPasswords().Count(lines);

    public string RemoveEndOfLineText(string line)=> EndOfLine().Replace(line, "");

    public string[] ListLinesWithPasswords(string[] lines)
    {
        List<string> passwords = [];
        passwords.AddRange(from line in lines let match = FindPasswords().Match(line) select match.Success ? $"{match.Value}: {line}" : $"--------: {line}");
        return passwords.ToArray();
    }

    [GeneratedRegex(@"^(?:\[TRC\]|\[DBG\]|\[INF\]|\[WRN\]|\[ERR\]|\[FTL\])")]
    private static partial Regex ValidLogLine();
    
    [GeneratedRegex(@"\<\W{1,3}\>")]
    private static partial Regex SplitLogLine();
    
    [GeneratedRegex(@"[""']\s*.*?(?i)p(?-i)a(?i)s(?-i)s(?i)w(?-i)o(?i)r(?-i)d\s*.*?[""']", RegexOptions.None, "en-GB")]
    private static partial Regex QuotedPasswords();
    
    [GeneratedRegex(@"end-of-line\d+")]
    private static partial Regex EndOfLine();
    
    [GeneratedRegex(@"(?i)password\w+", RegexOptions.None, "en-GB")]
    private static partial Regex FindPasswords();
}
