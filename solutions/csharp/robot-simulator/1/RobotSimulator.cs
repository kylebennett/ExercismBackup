using System;

public enum Direction
{
    North,
    East,
    South,
    West
}

public class RobotSimulator(Direction direction, int x, int y)
{
    public Direction Direction => direction;

    public int X => x;

    public int Y => y;

    public void Move(string instructions)
    {
        foreach (var i in instructions)
        {
            switch (i)
            {
                case 'R':
                    direction = direction switch
                    {
                        Direction.North => Direction.East,
                        Direction.East => Direction.South,
                        Direction.South => Direction.West,
                        Direction.West => Direction.North,
                        _ => direction
                    };
                    break;
                case 'L':
                    direction = direction switch
                    {
                        Direction.North => Direction.West,
                        Direction.East => Direction.North,
                        Direction.South => Direction.East,
                        Direction.West => Direction.South,
                        _ => direction
                    };
                    break;
                case 'A':
                    switch (direction)
                    {
                        case Direction.North:
                            y++;
                            break;
                        case Direction.East:
                            x++;
                            break;
                        case Direction.South:
                            y--;
                            break;
                        case Direction.West:
                            x--;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
                    }
                    break;
            }
        }
    }
}