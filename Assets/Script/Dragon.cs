using UnityEngine;

public class Dragon : Monsters
{
    public override int LootGold => 25;

    public void InitializeDragon(string name)
    {
        base.Init(name, 100, 25);
    }

    public override void Roar()
    {
        Debug.Log($"Goblin Roar Grrrrrrrr!!!");
    }

    public override void Attack(Character target)
    {
        base.Attack(target);
        Debug.Log($"{Name} Fire Breath {AttackPower} Damage");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
