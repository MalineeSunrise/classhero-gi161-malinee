using UnityEngine;

public class Orc : Monsters
{
    public override int LootGold => 15;

    public void InitializeOrc(string name)
    {
        base.Init(name, 100, 20);
    }

    public override void Roar()
    {
        Debug.Log($"Goblin Roar Awkkkkkkkk!!!");
    }

    public override void Attack(Character target)
    {
        base.Attack(target);
        Debug.Log($"{Name} Hit! {AttackPower} Damage");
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
