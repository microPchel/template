using Lab3.Core.Models;

namespace Lab3.Core.Modifiers.Interfaces;

public interface IModifier
{
    void Apply(Creature creature);
}