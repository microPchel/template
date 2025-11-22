using Lab3.Core.Creatures;
using Lab3.Core.Models;

namespace Lab3.Core.Factories;

public class ImmortalHorrorFactory : ICreatureFactory
{
    public Creature CreateCreature() => new ImmortalHorror();
}