using System;

abstract class Character(string characterType)
{
    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable() => false;

    public override string ToString() => $"Character is a {characterType}";
}

internal class Warrior() : Character("Warrior")
{
    public override int DamagePoints(Character target) => target.Vulnerable() ? 10 : 6;
}

internal class Wizard() : Character("Wizard")
{
    private bool _spellPrepared;

    public override int DamagePoints(Character target) => _spellPrepared ? 12 : 3;

    public override bool Vulnerable() => !_spellPrepared;

    public void PrepareSpell() => _spellPrepared = true;
}
