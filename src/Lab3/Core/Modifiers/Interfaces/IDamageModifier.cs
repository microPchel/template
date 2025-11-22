using Lab3.Core.Models;

namespace Lab3.Core.Modifiers.Interfaces;

public interface IDamageModifier : IModifier
{
    int ModifyDamage(int damage, Creature target);

    void AfterDamage(Creature target, int damage);
}