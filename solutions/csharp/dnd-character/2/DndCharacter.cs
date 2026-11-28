using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

public class DndCharacter
{
    public int Strength { get; } = Ability();
    public int Dexterity { get; } = Ability();
    public int Constitution { get; } = Ability();
    public int Intelligence { get; } = Ability();
    public int Wisdom { get; } = Ability();
    public int Charisma { get; } = Ability();
    public int Hitpoints => 10 + Modifier(Constitution);

    public static int Modifier(int score) => (int) Math.Floor((decimal)(score - 10) / 2);
    
    private static readonly Random Rand = new();

    public static int Ability()
    {
        List<int> rolls = [];

        for (int i = 0; i < 4; i++)
        {
            rolls.Add(Rand.Next(1, 7));
        }

        return rolls.OrderDescending().Take(3).Sum();
    }

    public static DndCharacter Generate() => new();
}
