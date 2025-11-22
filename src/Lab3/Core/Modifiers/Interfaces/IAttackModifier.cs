using Lab3.Core.Models;

namespace Lab3.Core.Modifiers.Interfaces;

public interface IAttackModifier : IModifier
{
    void BeforeAttack(Creature attacker, Creature target);

    void AfterAttack(Creature attacker, Creature target);
}