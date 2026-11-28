using System;
using System.Collections.Generic;
using System.Linq;

public class GradeSchool
{
    private readonly Dictionary<string, int> enrolled = new Dictionary<string, int>();
    
    public bool Add(string student, int grade) => enrolled.TryAdd(student, grade);

    public IEnumerable<string> Roster() => enrolled.OrderBy(s => s.Value).ThenBy(s => s.Key).Select(s => s.Key);

    public IEnumerable<string> Grade(int grade) => enrolled.Where(s => s.Value == grade).Select(s=> s.Key).OrderBy(s => s);
}