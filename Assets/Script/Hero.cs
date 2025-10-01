//using System.Diagnostics;
using UnityEngine;

public class Hero : Character 
{
    public int Gold { get; protected set; }

    public void InitHero(string newName, int newHealth, int attack)
    {
        base.Init(newName, newHealth, attack);
        Gold = 0;
    }

    //Method
    public void EarnGold(int lootGold)
    {
        Gold = Mathf.Clamp(Gold + lootGold, 0, 999);

        //Gold += lootGold;
        Debug.Log($"EarnGold: {Gold}");

    }

    public override void Showstate()
    {
        base.Showstate();
        Debug.Log($"{Name} Current gold : {Gold} | IsAlive {IsAlive()}");
    }

    public void Heal(int amount)
    {
        Health = Mathf.Clamp(Health + amount, 0, maxHealth);
        Debug.Log($"Hero {name} Heal : {amount} HP");
    }

    public override void Attack(Character target)
    {
        target.TakeDamage(AttackPower);
        Debug.Log($"Hero {Name} using Sword Attack {target.Name}");
    }

    public override void Attack(Character target, int bonotAttack)
    {
        int damage = AttackPower + bonotAttack;
        target.TakeDamage(damage);
        Debug.Log($"Hero {Name} using special(Crit!) skill Attack {target.Name}");
    }

    public override void OnDefeated()
    {
        throw new System.NotImplementedException();
    }
}

