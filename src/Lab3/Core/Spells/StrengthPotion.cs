using Lab3.Core.Models;
using System.Reflection;

namespace Lab3.Core.Spells;

public class StrengthPotion : ISpell
{
    public void Apply(Creature creature)
    {
        PropertyInfo? attackProperty = creature.GetType().GetProperty("Attack");
        if (attackProperty != null && attackProperty.CanWrite)
        {
            attackProperty.SetValue(creature, creature.Attack + 5);
        }
    }
}