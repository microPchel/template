using Lab3.Core.Models;
using Lab3.Core.Modifiers.Interfaces;

namespace Lab3.Core.Modifiers.Concrete;

public class DoubleAttackModifier : IAttackModifier
{
    private bool _hasAttacked = false;

    public void BeforeAttack(Creature attacker, Creature target)
    {
    }

    public void AfterAttack(Creature attacker, Creature target)
    {
        if (!_hasAttacked && attacker.IsAlive && attacker is ModifiableCreature)
        {
            _hasAttacked = true;

            target.TakeDamage(attacker.Attack);
        }
    }

    public void Apply(Creature creature)
    {
    }
}