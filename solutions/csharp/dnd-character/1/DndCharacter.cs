using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

public class DndCharacter
{
    public int Strength { get; private init; }
    public int Dexterity { get; private init; }
    public int Constitution { get; private init; }
    public int Intelligence { get; private init; }
    public int Wisdom { get; private init; }
    public int Charisma { get; private init; }
    public int Hitpoints { get; private set; }

    public static int Modifier(int score) => (int) Math.Floor((decimal)(score - 10) / 2);
    
    private static readonly Random Rand = new();

    public static int Ability()
    {
        List<int> rolls = [];

        for (int i = 0; i < 4; i++)
        {
            rolls.Add(Rand.Next(1, 7));
        }

        rolls.Remove(rolls.Min());
        return rolls.Sum();
    }

    public static DndCharacter Generate()
    {
        DndCharacter character = new DndCharacter
        {
            Strength = Ability(),
            Charisma = Ability(),
            Constitution = Ability(),
            Dexterity = Ability(),
            Intelligence = Ability(), 
            Wisdom = Ability()
        };

        var mod = Modifier(character.Constitution);
        character.Hitpoints = 10 + mod;

        return character;
    }
}
