using Lab3.Core.Models;

namespace Lab3.Core.Creatures;

public class ViciousFighter : Creature
{
    public ViciousFighter() : base(1, 6) { }

    public override void TakeDamage(int damage)
    {
        int originalHealth = Health;
        base.TakeDamage(damage);

        if (Health > 0 && originalHealth > Health)
        {
            Attack *= 2;
        }
    }
}