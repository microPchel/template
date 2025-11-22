using Lab3.Core.Models;

namespace Lab3.Core.Spells;

public interface ISpell
{
    void Apply(Creature creature);
}