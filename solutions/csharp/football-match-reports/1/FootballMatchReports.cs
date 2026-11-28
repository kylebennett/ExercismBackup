using System;

public static class PlayAnalyzer
{
    public static string AnalyzeOnField(int shirtNum)
    {
        switch (shirtNum)
        {
            case 1: return "goalie";
            case 2: return "left back";
            case 3:
            case 4:
                return "center back";
            case 5: return "right back";
            case 6:
            case 7:
            case 8:
                return "midfielder";
            case 9: return "left wing";
            case 10: return "striker";
            case 11: return "right wing";
            default: throw new ArgumentOutOfRangeException();
        }
    }

    public static string AnalyzeOffField(object report)
    {
        switch (report)
        {
            case int i: return $"There are {i} supporters at the match.";
            case string i: return i;
            case Foul i: return i.GetDescription();
            case Injury i: return $"Oh no! {i.GetDescription()} Medics are on the field.";
            case Incident i: return i.GetDescription(); 
            case Manager i:
                var club = !string.IsNullOrEmpty(i.Club) ? $" ({i.Club})" : "";
                return $"{i.Name}{club}";
            default: throw new ArgumentException();
        }
    }
}
