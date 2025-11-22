using Lab3.Core.Creatures;
using Lab3.Core.Models;
using Lab3.Core.Modifiers.Concrete;

namespace Lab3.Core.Factories;

public class AmuletMasterFactory : ICreatureFactory
{
    public Creature CreateCreature()
    {
        var creature = new AmuletMaster();
        var modifiable = new ModifiableCreature(creature);
        modifiable.AddModifier(new MagicShieldModifier());
        modifiable.AddModifier(new DoubleAttackModifier());
        return modifiable;
    }
}