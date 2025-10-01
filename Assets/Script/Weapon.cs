using UnityEngine;

public class Weapon : MonoBehaviour
{
    public string WeaponName { get; private set; }

    public int BonutDamage { get; private set; }

    public void InitWeaon(string weaponName, int weaponDramage)
    {
        WeaponName = weaponName;
        BonutDamage = weaponDramage;
    }

}
