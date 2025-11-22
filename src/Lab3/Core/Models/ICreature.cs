namespace Lab3.Core.Models;

public interface ICreature
{
    int Attack { get; }

    int Health { get; }

    void TakeDamage(int damage);

    bool CanAttack { get; }

    bool IsAlive { get; }
}