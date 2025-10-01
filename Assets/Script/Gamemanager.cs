using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Threading;

public class Gamanager : MonoBehaviour
{
    public Hero hero1;
    public List<Monsters> monstersPrefabs;
   
    public List<Monsters> monsters = new List<Monsters>();
    public Monsters currentMonsters;

    public List<Weapon> weaponsPrefabs;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Weapon Sword = Instantiate(weaponsPrefabs[0], new Vector3(-3, -1, 0), Quaternion.identity);
        Weapon Axe = Instantiate(weaponsPrefabs[1], new Vector3(-1, -1, 0), Quaternion.identity);

        Sword.InitWeaon("Sword", 10);
        Axe.InitWeaon("Axe", 8);

        hero1.Init("Yasuo", 100, 35);
        hero1.Showstate();

        //spawn MOnsters From prefabs
        Monsters goblinObj = Instantiate(monstersPrefabs[0]);
        Goblin goblinMonsters = goblinObj.GetComponent<Goblin>();
        if (goblinMonsters != null)
        {
            goblinMonsters.InitializeGoblin("Little Goblin");
        }
        monsters.Add(goblinMonsters);

        Monsters orcObj = Instantiate(monstersPrefabs[1]);
        Orc orcMonsters = orcObj.GetComponent<Orc>();
        if (orcMonsters != null)
        {
            orcMonsters.InitializeOrc("Black Goblin");
        }
        monsters.Add(orcMonsters);

        Monsters dragonObj = Instantiate(monstersPrefabs[2]);
        Dragon dragonMonsters = dragonObj.GetComponent<Dragon>();
        if (dragonMonsters != null)
        {
            dragonMonsters.InitializeDragon("Fire Goblin");
        }
        monsters.Add(dragonMonsters);

        hero1.EquipWeapon(Sword);
        monsters[1].EquipWeapon(Axe);

        hero1.Attack(monsters[1], hero1.EquippedWeapon);
        monsters[1].Attack(hero1, monsters[1].EquippedWeapon);


        foreach (Monsters m in monsters)
        {
            m.Showstate();
            m.Roar();
            m.Attack(hero1);
        }
    }

}


