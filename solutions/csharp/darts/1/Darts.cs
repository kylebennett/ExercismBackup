using System;

public static class Darts
{
    public static int Score(double x, double y)
    {
        var dist = Math.Sqrt((x * x) + (y * y));

        return dist switch
        {
            <= 1 => 10,
            <= 5 => 5,
            <= 10 => 1,
            _ => 0
        };
    }
}
