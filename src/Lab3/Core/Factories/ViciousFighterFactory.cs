using Lab3.Core.Creatures;
using Lab3.Core.Models;

namespace Lab3.Core.Factories;

public class ViciousFighterFactory : ICreatureFactory
{
    public Creature CreateCreature() => new ViciousFighter();
}