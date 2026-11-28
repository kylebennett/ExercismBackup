using System;
using System.Collections.Generic;
using System.Linq;

public class GradeSchool
{
    private readonly Dictionary<string, int> enrolled = new Dictionary<string, int>();
    
    public bool Add(string student, int grade) => enrolled.TryAdd(student, grade);

    public IEnumerable<string> Roster()
    {
        var roster = new List<string>();
        for (var i = 1; i <= 12; i++)
        {
            roster.AddRange(Grade(i));
        }
        return roster;
    }

    public IEnumerable<string> Grade(int grade) => enrolled.Keys.Where(student => enrolled[student] == grade).Order().ToList();
}