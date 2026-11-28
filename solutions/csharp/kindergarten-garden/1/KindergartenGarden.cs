using System;
using System.Collections.Generic;
using System.Linq;

public enum Plant
{
    Violets,
    Radishes,
    Clover,
    Grass
}

public class KindergartenGarden
{
    private Dictionary<int, string> _studentPlants = new Dictionary<int, string>();
    
    private readonly string[] students = new []
    {
        "Alice", "Bob", "Charlie", "David", "Eve", "Fred", "Ginny", "Harriet", "Ileana", "Joseph", "Kincaid", "Larry"
    };
    
    public KindergartenGarden(string diagram)
    {
        var rows = diagram.Split('\n');

        foreach (var row in rows)
        {
            for(int i=0; i < row.Length; i+=2)
            {
                string plants = row.Substring(i, 2);
                if (!_studentPlants.TryAdd(i/2, plants))
                {
                    _studentPlants[i/2] += plants;
                }
            }
        }
    }

    public IEnumerable<Plant> Plants(string student)
    {
        var results = new List<Plant>();
        
        var index = Array.IndexOf(students, student);
        var plants = _studentPlants[index];

        foreach (char c in plants.ToCharArray())
        {
            switch (c)
            {
                case 'G': 
                    results.Add(Plant.Grass);
                    break;
                case 'C':
                    results.Add(Plant.Clover);
                    break;
                case 'R':
                    results.Add(Plant.Radishes);
                    break;
                case 'V':
                    results.Add(Plant.Violets);
                    break;
            }
        }
        
        return results;
    }
}