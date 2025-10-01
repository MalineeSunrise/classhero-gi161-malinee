using UnityEditor.Build;
using UnityEngine;

public abstract class Character : MonoBehaviour // abstract can't use contruc
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private string name;
    public string Name { get => name; set => name = string.IsNullOrEmpty(value) ? "Unknown Hero" : value; }

    public int Health { get; protected set; }
    protected int maxHealth = 100;

    public Weapon EquippedWeapon { get; private set; }

    private int attackPower;
    public int AttackPower { get => attackPower; set => attackPower = value; }

    //Constructor (For create object) In unity we use Intitialze
    public void  Init(string newName, int newHealth, int attack)
    {
        Name = newName;
        Health = newHealth;
        AttackPower = attack;
    }


    //Method
    public void TakeDamage(int damage)
    {
        //Health -= damage;
        Health = Mathf.Clamp(Health - damage, 0, maxHealth);

        /*Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
        else if (Health > maxHealth)
        {
            Health = maxHealth;
        }*/

        Debug.Log($"{Name}, Take {damage} Damage!, Current Health : {Health}");
    }

    public bool IsAlive()
    {
        return (Health > 0);
    }

    public virtual void Showstate()
    {
        Debug.Log($"Name: {Name}| Health : {Health} | AttackPower {attackPower}");
    }


    /*public virtual void Attack(Character target)
    {
        target.TakeDamage(AttackPower);
    }*/

    public abstract void Attack(Character target);

    public virtual void Attack(Character target, Weapon weapon)
    {
        if (weapon != null)
        {
            int damage = AttackPower + weapon.BonutDamage;
            target.TakeDamage(damage);
            Debug.Log($"{Name} Use a {weapon.WeaponName} with Bonut {weapon.BonutDamage}" +
                $" deal total {damage} damage to {target.Name}");
        }
    }

    //Method Ovverloading
    public abstract void Attack(Character target, int bonutAttack);

    public abstract void OnDefeated();

    public void EquipWeapon(Weapon weapon)
    {
        EquippedWeapon = weapon;
    }

}
