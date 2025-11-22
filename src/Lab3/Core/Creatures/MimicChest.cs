using Lab3.Core.Models;

namespace Lab3.Core.Creatures;

public class MimicChest : Creature
{
    public MimicChest() : base(1, 1) { }

    public void CopyStats(Creature target)
    {
        Attack = Math.Max(Attack, target.Attack);
        Health = Math.Max(Health, target.Health);
    }
}