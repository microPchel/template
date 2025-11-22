using Lab3.Core.Models;

namespace Lab3.Core.Creatures;

public class BattleAnalyst : Creature
{
    private bool _hasBonus = false;

    public BattleAnalyst() : base(2, 4) { }

    public void ApplyBattleBonus()
    {
        if (!_hasBonus)
        {
            Attack += 2;
            _hasBonus = true;
        }
    }
}