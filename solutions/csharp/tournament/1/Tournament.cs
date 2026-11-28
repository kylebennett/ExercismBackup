using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using Xunit.Sdk;

public static class Tournament
{
    private static  string _tableHeader = "Team                           | MP |  W |  D |  L |  P";
    public static void Tally(Stream inStream, Stream outStream)
    {
        Dictionary<string, TeamStats> teams = [];
        StreamReader reader = new StreamReader(inStream);

        while (!reader.EndOfStream)
        {
            var line = reader.ReadLine();
            if (line == null) break;
            
            var input = line.Split(';');

            var home = input[0];
            var away = input[1];
            var result = input[2];
            
            if (!teams.TryGetValue(home, out var homeStats))
            {
                homeStats = new TeamStats();
                teams.Add(home, homeStats);
            }

            if (!teams.TryGetValue(away, out var awayStats))
            {
                awayStats = new TeamStats();
                teams.Add(away, awayStats);
            }

            teams[home] = CalculateStats(homeStats, true,  result);
            teams[away] = CalculateStats(awayStats, false, result);
        }

        var orderedStats = teams.OrderByDescending(team => team.Value.Points).ThenBy(team => team.Key).ToList();

        using var writer = new StreamWriter(outStream);
        writer.NewLine = "\n";
        writer.Write(_tableHeader);
        foreach (var (name, stats) in orderedStats)
        {
            writer.Write(writer.NewLine);
            writer.Write($"{name, -31}|{stats.Played, 3} |{stats.Won, 3} |{stats.Drew, 3} |{stats.Lost, 3} |{stats.Points, 3}");
        }
    }

    private static TeamStats CalculateStats(TeamStats stats, bool isHome,  string result)
    {
        stats.Played++;

        if (isHome)
        {
            stats.Won += result == "win" ? 1 : 0;
            stats.Drew += result == "draw" ? 1 : 0;
            stats.Lost += result == "loss" ? 1 : 0;
        }
        else
        {
            stats.Lost += result == "win" ? 1 : 0;
            stats.Drew += result == "draw" ? 1 : 0;
            stats.Won += result == "loss" ? 1 : 0;
        }

        stats.Points += result switch
        {
            "win" => isHome ? 3 : 0,
            "loss" => isHome ? 0 : 3,
            "draw" => 1,
            _ => 0
        };

        return stats;
    }
    
    private record struct TeamStats()
    {
        internal int Played = 0;
        internal int Won = 0;
        internal int Drew = 0;
        internal int Lost = 0;
        internal int Points = 0;
    }
}
