using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Weapon
/// 
/// The base weapon class
/// </summary>
public class Weapon : Item
{
    private TextAsset weaponTextAsset;

    /// <summary>
    /// cost of the weapon in the store
    /// </summary>
    internal int cost;

    /// <summary>
    /// number of attacks this weapon has
    /// </summary>
    internal int numAttacks;

    /// <summary>
    /// maximum ammo
    /// </summary>
    internal int ammoMax;

    /// <summary>
    /// maga mmo
    /// </summary>
    internal int ammoMag;

    /// <summary>
    /// reload time
    /// </summary>
    internal float reloadTime;

    /// <summary>
    /// collision radius of the sphere
    /// </summary>
    internal float collisionRadius;

    protected List<Attack> attacks = new();

    /// <summary>
    /// "general" weapon state enum shared between all weapons
    /// TODO: may get grid of this
    /// </summary>
    public enum WeaponState
    {
        Inactive = 0,
        Active = 1,
        Fired = 2,
    };

    /// <summary>
    /// Attack activation type
    /// </summary>
    public enum AttackActivationType
    {
        PressMouse = 0,
        HoldMouse = 1,
    };

    internal WeaponState state; 

    private AttackActivationType activationType; 

    public void LoadConfig()
    {
        string configFilePath = WeaponManager.WEAPON_PATH + GameUtils.GetNonCloneName(name);
        weaponTextAsset = AssetManager.LoadAsset<TextAsset>(configFilePath);
        
        ConfigParser.Parse(weaponTextAsset.text);

        itemName = ConfigParser.GetValue("Weapon", "Name");
        description = ConfigParser.GetValue("Weapon", "Description");

        if (string.IsNullOrWhiteSpace(itemName))
            Debug.LogWarning("Weapon::LoadConfig - no weapon name specified, you won't be able to see it");

        // all non strings
        bool success = int.TryParse(ConfigParser.GetValue("Weapon", "Cost"), out cost)
        | int.TryParse(ConfigParser.GetValue("Weapon", "AmmoMax"), out ammoMax)
        | int.TryParse(ConfigParser.GetValue("Weapon", "AmmoMag"), out ammoMag)
        | float.TryParse(ConfigParser.GetValue("Weapon", "ReloadTime"), out reloadTime)
        | float.TryParse(ConfigParser.GetValue("Weapon", "CollisionRadius"), out collisionRadius);

        if (!success)
            Debug.LogWarning("Weapon::LoadConfig - some weapon parameters failed to load - this may be a problem");
        
        success = int.TryParse(ConfigParser.GetValue("Attacks", "NumAttacks"), out numAttacks);
        
        // optional. load the image path
        inventoryPreviewImagePath = ConfigParser.GetValue("Weapon", "InventoryPreviewImagePath");

        if (!success)
        {
            Debug.LogError("Weapon::LoadConfig - numAttacks not specified!");
            return; 
        }

        // load the attack activation type
        if (!Enum.TryParse<AttackActivationType>(ConfigParser.GetValue("Weapon", "AttackActivationType"), out activationType))
            activationType = AttackActivationType.PressMouse;

        if (numAttacks == 0)
        {
            Debug.LogError("Weapon::LoadConfig - no attacks specified!");
            return;         
        }

        // load the attacks
        for (int i = 0; i < numAttacks; i++)
        {
            string attackName = ConfigParser.GetValue("Attacks", "Attack" + i);
            
            if (string.IsNullOrWhiteSpace(attackName))
                Debug.LogWarning("Weapon::LoadConfig - Failed to load attack #" + i);
            else
            {
                Attack attack = AttackFactory.InstantiateAttack(attackName);

                attack.weapon = this;

                if (attack == null)
                    Debug.LogWarning("Weapon::LoadConfig - Attack " + i + " (" + attackName + ")" + " doesn't exist!");
                else
                {
                    if (!attack.Load())
                        Debug.LogWarning("Weapon::LoadConfig - Failed to load attack assets for the attack " + attackName + "!");
                    else
                        attacks.Add(attack);
                }
            }
        }
    }
     
    // Update is called once per frame
    public override void Update()
    {
        if (Mouse.current == null)
            return;

        // current control setup: 
        // attack1: left mouse
        // attack2: right mouse
        // attack3: middle mouse

        bool leftPressed = false;
        bool rightPressed = false;
        bool middlePressed = false; 

        switch (activationType)
        {
            case AttackActivationType.PressMouse:
                leftPressed = Mouse.current.leftButton.wasPressedThisFrame;
                rightPressed = Mouse.current.rightButton.wasPressedThisFrame;
                middlePressed = Mouse.current.middleButton.wasPressedThisFrame;
                break;
            case AttackActivationType.HoldMouse:
                leftPressed = Mouse.current.leftButton.isPressed;
                rightPressed = Mouse.current.rightButton.isPressed;
                middlePressed = Mouse.current.middleButton.isPressed;
                break;
        }
        
        // TODO: Reload Time

        if (attacks.Count > 0 && leftPressed) // todo: reload
            attacks[0].Execute();
        
        if (attacks.Count > 1 && rightPressed)
            attacks[1].Execute();

        if (attacks.Count > 2 && middlePressed)
            attacks[2].Execute();
    }

    public override void FixedUpdate()
    {
        foreach (Attack attack in attacks)
        {
            if (attack.active)
                attack.FixedUpdate();
        }    
    }
    
    // for non-rigidbody 

    void OnTriggerEnter(Collider other)
    {
        foreach (Attack attack in attacks)
        {
            if (attack.active)
                attack.OnTriggerEnter(other);
        }
    }

    // for rigidbody
    
    void OnCollisionEnter(Collision other)
    {
        foreach (Attack attack in attacks)
        {
            if (attack.active)
                attack.OnCollisionEnter(other);
        }       
    }

}
