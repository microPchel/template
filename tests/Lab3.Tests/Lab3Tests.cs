using Lab3.Core.Creatures;
using Lab3.Core.Models;
using Lab3.Core.Modifiers.Concrete;
using Xunit;

namespace Lab3.Tests;

public class Lab3Tests
{
    public class TestCreature : Creature
    {
        public TestCreature(int attack, int health) : base(attack, health)
        {
        }
    }

    [Fact]
    public void Creature_TakeDamage_ReducesHealth()
    {
        var creature = new TestCreature(2, 5);
        creature.TakeDamage(3);
        Assert.Equal(2, creature.Health);
    }

    [Fact]
    public void BattleAnalyst_ApplyBattleBonus_IncreasesAttack()
    {
        var analyst = new BattleAnalyst();
        analyst.ApplyBattleBonus();
        Assert.Equal(4, analyst.Attack);
    }

    [Fact]
    public void ViciousFighter_NonLethalDamage_DoublesAttack()
    {
        var fighter = new ViciousFighter();
        fighter.TakeDamage(3);
        Assert.Equal(2, fighter.Attack);
        Assert.Equal(3, fighter.Health);
    }

    [Fact]
    public void ImmortalHorror_FirstLethalDamage_RevivesWith1Health()
    {
        var horror = new ImmortalHorror();
        horror.TakeDamage(4);
        Assert.Equal(1, horror.Health);
        Assert.True(horror.IsAlive);
    }

    [Fact]
    public void MagicShield_BlocksFirstDamage()
    {
        var baseCreature = new TestCreature(2, 5);
        var creature = new ModifiableCreature(baseCreature);
        creature.AddModifier(new MagicShieldModifier());

        creature.TakeDamage(3);
        Assert.Equal(5, creature.Health);
    }

    [Fact]
    public void Battle_PlayerWins_WhenOpponentNoCreatures()
    {
        var table1 = new PlayerTable();
        var table2 = new PlayerTable();

        table1.AddCreature(new BattleAnalyst());

        var battle = new Battle(table1, table2);
        Core.Enums.BattleResult result = battle.Fight();

        Assert.Equal(Core.Enums.BattleResult.Player1Win, result);
    }

    [Fact]
    public void Battle_Draw_WhenBothPlayersNoAttackingCreatures()
    {
        var table1 = new PlayerTable();
        var table2 = new PlayerTable();

        var creature1 = new TestCreature(0, 5);
        var creature2 = new TestCreature(0, 5);

        table1.AddCreature(creature1);
        table2.AddCreature(creature2);

        var battle = new Battle(table1, table2);
        Core.Enums.BattleResult result = battle.Fight();

        Assert.Equal(Core.Enums.BattleResult.Draw, result);
    }

    [Fact]
    public void MimicChest_CopyStats_CopiesHigherStats()
    {
        var mimic = new MimicChest();
        var target = new TestCreature(5, 2);

        mimic.CopyStats(target);

        Assert.Equal(5, mimic.Attack);
        Assert.Equal(2, mimic.Health);
    }

    [Fact]
    public void PlayerTable_AddCreature_RespectsMaxLimit()
    {
        var table = new PlayerTable();

        for (int i = 0; i < 7; i++)
        {
            Assert.True(table.AddCreature(new TestCreature(1, 1)));
        }

        Assert.False(table.AddCreature(new TestCreature(1, 1)));
    }
}