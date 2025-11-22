using Lab3.Core.Models;
using Lab3.Core.Modifiers.Concrete;

namespace Lab3.Core.Spells;

public class ProtectionAmulet : ISpell
{
    public void Apply(Creature creature)
    {
        if (creature is ModifiableCreature modifiable)
        {
            modifiable.AddModifier(new MagicShieldModifier());
        }
    }
}