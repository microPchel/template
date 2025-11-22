using Lab3.Core.Models;
using Lab3.Core.Modifiers.Interfaces;

namespace Lab3.Core.Modifiers.Concrete;

public class MagicShieldModifier : IDamageModifier
{
    private bool _isActive = true;

    public int ModifyDamage(int damage, Creature target)
    {
        if (_isActive && damage > 0)
        {
            _isActive = false;
            return 0;
        }

        return damage;
    }

    public void AfterDamage(Creature target, int damage)
    {
    }

    public void Apply(Creature creature)
    {
    }
}