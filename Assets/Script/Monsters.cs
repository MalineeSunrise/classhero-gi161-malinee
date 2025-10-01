//using System.Diagnostics;
using UnityEngine;

public abstract class Monsters : Character 
{
    public bool MonsterDefeated;

    public abstract int LootGold { get; }

    public override void Showstate()
    {
        base.Showstate();
        Debug.Log($"{Name} lootgold : {LootGold}");
    }

    public abstract void Roar();

    public int DropReward()
    {
        return LootGold;
    }

    public override void Attack(Character target)
    {
        //base.Attack(target);
        target.TakeDamage(AttackPower);
        //Debug.Log($"Monster {Name} Bite the Hero {target.Name}");
    }

    public override void Attack(Character target, int bonutAttack)
    {
        int damage = (AttackPower * 2) + (bonutAttack / 2);
        target.TakeDamage(AttackPower);
        Debug.Log($"Monster {Name} Bite(Crit!) the Hero {target.Name}");
    }

    public override void OnDefeated()
    {
        throw new System.NotImplementedException();
    }
}