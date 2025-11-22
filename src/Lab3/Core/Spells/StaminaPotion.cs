using Lab3.Core.Models;
using System.Reflection;

namespace Lab3.Core.Spells;

public class StaminaPotion : ISpell
{
    public void Apply(Creature creature)
    {
        PropertyInfo? healthProperty = creature.GetType().GetProperty("Health");
        if (healthProperty != null && healthProperty.CanWrite)
        {
            healthProperty.SetValue(creature, creature.Health + 5);
        }
    }
}