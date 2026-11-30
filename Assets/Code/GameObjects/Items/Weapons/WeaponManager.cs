using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// WeaponManager
/// 
/// Loads weapons for ND2
/// </summary>
static class WeaponManager
{
    public const string WEAPON_PATH = "Weapons/";

    internal static GameObject[] weapons;

    internal static void Init()
    {
        weapons = AssetManager.LoadAssetsInFolder<GameObject>(WEAPON_PATH);

        if (weapons == null)
        {
            Debug.LogError("Failed to load weapons!");
            return;
        }

        foreach (GameObject weaponObject in weapons)
        {
            Weapon weapon = weaponObject.GetComponentInChildren<Weapon>(false);
            weapon.LoadConfig(); // load weapon config 
            // i might just move ammo to its own folder
        }
    }

    internal static GameObject GetWeaponObjectByName(string name)
    {
        foreach (GameObject weaponObject in weapons)
        {
            Weapon weapon = weaponObject.GetComponentInChildren<Weapon>(false);

            if (weapon.itemName.Equals(name))
                return weaponObject; 
        }

        return null;    
    }

    /// <summary>
    /// Convenience method to get the weapon class instance of a weapon object by name
    /// </summary>
    /// <param name="name">the name to get</param>
    /// <returns>A Weapon class instance including the object./</returns>
    internal static Weapon GetWeaponByName(string name)
    {
        foreach (GameObject weaponObject in weapons)
        {
            Weapon weapon = weaponObject.GetComponentInChildren<Weapon>(false);

            if (weapon.itemName.Equals(name))
                return weapon; 
        }

        return null;
    }
}
