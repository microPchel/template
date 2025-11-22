using Lab3.Core.Creatures;

namespace Lab3.Core.Models;

public class Battle
{
    private readonly PlayerTable _player1Table;
    private readonly PlayerTable _player2Table;
    private readonly Random _random = new();

    public Battle(PlayerTable player1, PlayerTable player2)
    {
        _player1Table = player1;
        _player2Table = player2;
    }

    public Enums.BattleResult Fight()
    {
        int turn = 0;
        const int maxTurns = 100;

        while (turn < maxTurns)
        {
            PlayerTable attackerTable = turn % 2 == 0 ? _player1Table : _player2Table;
            PlayerTable defenderTable = turn % 2 == 0 ? _player2Table : _player1Table;

            var attackingCreatures = attackerTable.GetAttackingCreatures().ToList();
            var defendingCreatures = defenderTable.GetAttackableCreatures().ToList();

            if (attackingCreatures.Count == 0 && defendingCreatures.Count == 0)
            {
                return Enums.BattleResult.Draw;
            }

            if (attackingCreatures.Count == 0)
            {
                turn++;
                continue;
            }

            if (defendingCreatures.Count == 0)
            {
                return turn % 2 == 0 ? Enums.BattleResult.Player1Win : Enums.BattleResult.Player2Win;
            }

            Creature attacker = attackingCreatures[_random.Next(attackingCreatures.Count)];
            Creature defender = defendingCreatures[_random.Next(defendingCreatures.Count)];

            PerformAttack(attacker, defender);

            _player1Table.RemoveDeadCreatures();
            _player2Table.RemoveDeadCreatures();

            turn++;
        }

        return Enums.BattleResult.Draw;
    }

    private void PerformAttack(Creature attacker, Creature defender)
    {
        if (attacker is BattleAnalyst analyst)
        {
            analyst.ApplyBattleBonus();
        }

        if (attacker is MimicChest mimic)
        {
            mimic.CopyStats(defender);
        }

        if (attacker is ModifiableCreature modifiableAttacker)
        {
            modifiableAttacker.BeforeAttack(defender);
        }

        defender.TakeDamage(attacker.Attack);

        if (attacker is ModifiableCreature modifiableAttackerAfter)
        {
            modifiableAttackerAfter.AfterAttack(defender);
        }
    }
}