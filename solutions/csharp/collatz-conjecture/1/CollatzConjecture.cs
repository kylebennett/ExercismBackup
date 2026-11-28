using System;

public static class CollatzConjecture
{
    public static int Steps(int number)
    {
        var steps = 0;

        switch (number)
        {
            case <= 0:
                throw new ArgumentOutOfRangeException();
            case <= 1:
                return steps;
        }

        do
        {
            number = number % 2 == 0 ? number / 2 : (number * 3) + 1;
            steps++;
        } while (number != 1);

        return steps;
    }
}