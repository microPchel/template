using Lab3.Core.Models;
using System.Reflection;

namespace Lab3.Core.Spells;

public class MagicMirror : ISpell
{
    public void Apply(Creature creature)
    {
        PropertyInfo? attackProperty = creature.GetType().GetProperty("Attack");
        PropertyInfo? healthProperty = creature.GetType().GetProperty("Health");

        if (attackProperty != null && healthProperty != null &&
            attackProperty.CanWrite && healthProperty.CanWrite)
        {
            int temp = creature.Attack;
            attackProperty.SetValue(creature, creature.Health);
            healthProperty.SetValue(creature, temp);
        }
    }
}