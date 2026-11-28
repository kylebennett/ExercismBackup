using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Tournament;

public static class Tournament
{
    private const string TableHeader = "Team                           | MP |  W |  D |  L |  P";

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

            switch (result)
            {
                case "win":
                    homeStats.Won++;
                    awayStats.Lost++;
                    break;
                case "draw":
                    homeStats.Drew++;
                    awayStats.Drew++;
                    break;
                case "loss":
                    homeStats.Lost++;
                    awayStats.Won++;
                    break;
            }

            teams[home] = homeStats;
            teams[away] = awayStats;
        }

        var orderedStats = teams.OrderByDescending(team => team.Value.Points).ThenBy(team => team.Key).ToList();

        using var writer = new StreamWriter(outStream);
        writer.NewLine = "\n";
        writer.Write(TableHeader);
        foreach (var (name, stats) in orderedStats)
        {
            writer.Write(writer.NewLine);
            writer.Write($"{name, -31}|{stats.Played, 3} |{stats.Won, 3} |{stats.Drew, 3} |{stats.Lost, 3} |{stats.Points, 3}");
        }
    }
    
    private record struct TeamStats()
    {
        internal int Played => Won + Drew + Lost;
        internal int Won = 0;
        internal int Drew = 0;
        internal int Lost = 0;
        internal int Points => (Won * 3) + Drew;
    }
}