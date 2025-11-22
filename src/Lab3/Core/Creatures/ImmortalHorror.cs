using Lab3.Core.Models;

namespace Lab3.Core.Creatures;

public class ImmortalHorror : Creature
{
    private bool _hasRevived = false;

    public ImmortalHorror() : base(4, 4) { }

    public override void TakeDamage(int damage)
    {
        if (!_hasRevived && Health - damage <= 0)
        {
            Health = 1;
            _hasRevived = true;
        }
        else
        {
            base.TakeDamage(damage);
        }
    }
}