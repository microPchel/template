namespace Lab3.Core.Models;

public class PlayerTable
{
    private const int MaxCreatures = 7;
    private readonly List<Creature> _creatures = new();

    public IReadOnlyList<Creature> Creatures => _creatures.AsReadOnly();

    public bool AddCreature(Creature creature)
    {
        if (_creatures.Count < MaxCreatures)
        {
            _creatures.Add(creature);
            return true;
        }

        return false;
    }

    public IEnumerable<Creature> GetAttackingCreatures()
    {
        return _creatures.Where(c => c.CanAttack);
    }

    public IEnumerable<Creature> GetAttackableCreatures()
    {
        return _creatures.Where(c => c.IsAlive);
    }

    public void RemoveDeadCreatures()
    {
        _creatures.RemoveAll(c => !c.IsAlive);
    }
}