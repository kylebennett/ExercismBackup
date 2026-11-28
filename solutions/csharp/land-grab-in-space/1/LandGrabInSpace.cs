using System;
using System.Collections.Generic;
using System.Linq;

public struct Coord
{
    public Coord(ushort x, ushort y)
    {
        X = x;
        Y = y;
    }

    public ushort X { get; }
    public ushort Y { get; }
}

public struct Plot(Coord topLeft, Coord topRight, Coord bottomLeft, Coord bottomRight)
{
    public Coord TopLeft = topLeft, TopRight = topRight, BottomLeft = bottomLeft, BottomRight = bottomRight;
}


public class ClaimsHandler
{
    private readonly List<Plot> _plots = [];
    private readonly HashSet<Plot> _stakedClaims = [];
    
    public void StakeClaim(Plot plot)
    {
        _stakedClaims.Add(plot);
        _plots.Add(plot);
    }

    public bool IsClaimStaked(Plot plot)
    {
        return _stakedClaims.Contains(plot);
    }

    public bool IsLastClaim(Plot plot)
    {
        return plot.Equals(_plots.LastOrDefault());
    }

    public Plot GetClaimWithLongestSide()
    {
        double longestSide = 0;
        Plot plotWithLongestSide = default;
        
        foreach (var plot in _stakedClaims)
        {
            var sides = new double[4];
            sides[0] = SideLength(plot.TopLeft, plot.TopRight);
            sides[1] = SideLength(plot.TopRight, plot.BottomRight);
            sides[2] = SideLength(plot.BottomRight, plot.BottomLeft);
            sides[3] = SideLength(plot.BottomLeft, plot.TopLeft);

            if (!(sides.Max() > longestSide)) continue;
            longestSide = sides.Max();
            plotWithLongestSide = plot;
        }

        return plotWithLongestSide;
    }

    private static double SideLength(Coord a, Coord b)
    {
        return Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    }
}
