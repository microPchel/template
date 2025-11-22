namespace Lab3.Core.Models;

public abstract class Creature : ICreature
{
    public int Attack { get; protected set; }

    public int Health { get; protected set; }

    public bool IsAlive => Health > 0;

    public bool CanAttack => IsAlive && Attack > 0;

    protected Creature(int attack, int health)
    {
        Attack = attack;
        Health = health;
    }

    public virtual void TakeDamage(int damage)
    {
        if (damage > 0)
        {
            Health -= damage;
        }
    }

    public override string ToString()
    {
        return $"({Attack}/{Health})";
    }
}