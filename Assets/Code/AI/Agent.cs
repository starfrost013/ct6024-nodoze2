using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Agent (October 1, 2026)
/// 
/// This is the base class for AI agents. An AI agent is an intelligent entity which has the capacity to make decisions based on a tree
/// </summary>
class Agent : MonoBehaviour
{
    private List<Sensor> sensors = new(); 

    protected Blackboard blackboard = new();

    /// <summary>
    /// evaluation of this is skipped if this is false, e.g. for not real shiz...
    /// </summary>
    protected bool active;

    protected GoalPlanner planner;


    internal virtual void Start()
    {
        AIManager.Add(this);

        //add some common blackboard items
        BlackboardObject<bool> playerIsDead = new BlackboardObject<bool>("PlayerIsDead", (() => GameManager.player.carInWorld.health == 0), (delegate (bool value) { if (value) GameManager.player.carInWorld.health = 0; }));
        BlackboardObject<float> playerHealth = new BlackboardObject<float>("PlayerHealth", (() => GameManager.player.carInWorld.health), (delegate (float value) { GameManager.player.carInWorld.health = value; }));

        BlackboardObject<string> playerWeapon0Name = new BlackboardObject<string>("PlayerWeapon0Name", () => {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(0);
            return (item == null) ? null : item.itemName;
        },
        delegate (string value) {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(0);

            if (item != null)
                item.itemName = value;
        });

        BlackboardObject<string> playerWeapon1Name = new BlackboardObject<string>("PlayerWeapon1Name", () => {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(1);
            return (item == null) ? null : item.itemName;
        },
        delegate (string value) {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(1);

            if (item != null) item.itemName = value;
        });

        BlackboardObject<string> playerWeapon2Name = new BlackboardObject<string>("PlayerWeapon2Name", () => {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(2);
            return (item == null) ? null : item.itemName;
        },
        delegate (string value) {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(2);

            if (item != null) item.itemName = value;
        });

        BlackboardObject<int> playerWeapon0Ammo = new BlackboardObject<int>("PlayerWeapon0Ammo", () => {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(0);

            if (item != null && item is Weapon) {
                Weapon weapon = (Weapon)item;
                return weapon.ammoMax;
            }

            return 0;
        },
        delegate (int value) {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(0);

            if (item != null && item is Weapon) {
                Weapon weapon = (Weapon)item;
                weapon.ammoMax = value;
            }
        });

        BlackboardObject<int> playerWeapon1Ammo = new BlackboardObject<int>("PlayerWeapon1Ammo", () => {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(1);

            if (item != null && item is Weapon)
            {
                Weapon weapon = (Weapon)item;
                return weapon.ammoMax;
            }

            return 0;
        },
        delegate (int value) {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(2);

            if (item != null && item is Weapon)
            {
                Weapon weapon = (Weapon)item;
                weapon.ammoMax = value;
            }
        });

        BlackboardObject<int> playerWeapon2Ammo = new BlackboardObject<int>("PlayerWeapon2Ammo", () => {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(2);

            if (item != null && item is Weapon)
            {
                Weapon weapon = (Weapon)item;
                return weapon.ammoMax;
            }

            return 0;
        },
        delegate (int value) {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(2);

            if (item != null && item is Weapon)
            {
                Weapon weapon = (Weapon)item;
                weapon.ammoMax = value;
            }
        });

        BlackboardObject<Vector3> playerPosition = new BlackboardObject<Vector3>("PlayerPosition", () =>
        {
            return GameManager.player.carInWorld.transform.position;

        },
        delegate (Vector3 value)
        {
            GameManager.player.carInWorld.transform.position = value;
        });

        blackboard.Add(playerIsDead);
        blackboard.Add(playerHealth);
        blackboard.Add(playerWeapon0Name);
        blackboard.Add(playerWeapon1Name);
        blackboard.Add(playerWeapon2Name);
        blackboard.Add(playerWeapon0Ammo);
        blackboard.Add(playerWeapon1Ammo);
        blackboard.Add(playerWeapon2Ammo);
        blackboard.Add(playerPosition);
    }

    internal virtual void OnEvent(AIEventType evt)
    {

    }

    internal virtual void FixedUpdate()
    {
        
    }

    /// <summary>
    /// return the goal effects on the world state
    /// </summary>
    /// <returns></returns>
    internal virtual Goal GetGoal()
    {
        Debug.LogWarning("WARNING : NO GOALS");
        return new Goal(); // empty
    } 
}