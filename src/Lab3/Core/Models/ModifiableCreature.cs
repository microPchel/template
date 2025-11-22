using Lab3.Core.Modifiers.Interfaces;

namespace Lab3.Core.Models;

public class ModifiableCreature : Creature
{
    private readonly List<IModifier> _modifiers = new();

    public ModifiableCreature(Creature baseCreature)
        : base(baseCreature.Attack, baseCreature.Health)
    {
    }

    public void AddModifier(IModifier modifier)
    {
        _modifiers.Add(modifier);
        modifier.Apply(this);
    }

    public override void TakeDamage(int damage)
    {
        var damageModifiers = _modifiers.OfType<IDamageModifier>().ToList();
        int modifiedDamage = damage;

        foreach (IDamageModifier modifier in damageModifiers)
        {
            modifiedDamage = modifier.ModifyDamage(modifiedDamage, this);
        }

        base.TakeDamage(modifiedDamage);

        foreach (IDamageModifier modifier in damageModifiers)
        {
            modifier.AfterDamage(this, modifiedDamage);
        }
    }

    public void BeforeAttack(Creature target)
    {
        var attackModifiers = _modifiers.OfType<IAttackModifier>().ToList();
        foreach (IAttackModifier modifier in attackModifiers)
        {
            modifier.BeforeAttack(this, target);
        }
    }

    public void AfterAttack(Creature target)
    {
        var attackModifiers = _modifiers.OfType<IAttackModifier>().ToList();
        foreach (IAttackModifier modifier in attackModifiers)
        {
            modifier.AfterAttack(this, target);
        }
    }
}