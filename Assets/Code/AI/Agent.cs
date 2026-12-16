using NUnit.Framework.Internal;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.UI;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

/// <summary>
/// Agent (October 1, 2026)
/// 
/// This is the base class for AI agents. An AI agent is an intelligent entity which has the capacity to make decisions based on a tree
/// </summary>
class Agent : MonoBehaviour
{
    protected List<Sensor> sensors = new(); 

    /// <summary>
    /// attacks that this agent can use
    /// </summary>
    protected List<Weapon> weapons = new();

    protected Blackboard blackboard = new();

    /// <summary>
    /// evaluation of this is skipped if this is false, e.g. for not real shiz...
    /// </summary>
    protected bool active;

    protected GoalPlanner planner = new();

    /// <summary>
    /// this agent's health
    /// </summary>
    protected int health;

    /// <summary>
    /// heal amount 
    /// </summary>
    protected int healAmount;

    /// <summary>
    /// The action plan!
    /// </summary>
    protected Queue<Action> actionPlan = new();

    protected List<Action> availableActions = new();

    private int MINIMUM_RANGE_DISTANCE = 2;

    private int MINIMUM_VISIBILITY_DISTANCE = 50;

    // protected considered same as internal for purposes of determining if a method is higher accessibility so just create a method
    internal Blackboard GetBlackboard() { return blackboard; }

    internal virtual void Start()
    {
        AIManager.Add(this);

        //add some common blackboard items
        BlackboardObject<bool> playerIsDead = new("PlayerIsDead", (() => GameManager.player.carInWorld.health == 0), (delegate (bool value) { if (value) GameManager.player.carInWorld.health = 0; }));
        BlackboardObject<bool> playerInRange = new("PlayerInRange", (() =>
        {
            float distance = Pathfinding.GetDistance(blackboard.Get<Transform>("PlayerTransform").Get().position, blackboard.Get<Transform>("MyTransform").Get().position);
            return (distance <= MINIMUM_RANGE_DISTANCE);

        }));
        BlackboardObject<bool> playerInSight = new("PlayerInSight", (() =>
        {
            float distance = Pathfinding.GetDistance(blackboard.Get<Transform>("PlayerTransform").Get().position, blackboard.Get<Transform>("MyTransform").Get().position);
            return (distance <= MINIMUM_VISIBILITY_DISTANCE);

        }));

        BlackboardObject<bool> iAmHealed = new("IAmHealed", (() => health < 25));
        BlackboardObject<float> playerHealth = new("PlayerHealth", (() => GameManager.player.carInWorld.health), (delegate (float value) { GameManager.player.carInWorld.health = value; }));

        BlackboardObject<string> playerWeapon0Name = new("PlayerWeapon0Name", () => {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(0);
            return (item == null) ? null : item.itemName;
        },
        delegate (string value) {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(0);

            if (item != null)
                item.itemName = value;
        });

        BlackboardObject<string> playerWeapon1Name = new("PlayerWeapon1Name", () => {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(1);
            return (item == null) ? null : item.itemName;
        },
        delegate (string value) {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(1);

            if (item != null) item.itemName = value;
        });

        BlackboardObject<string> playerWeapon2Name = new("PlayerWeapon2Name", () => {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(2);
            return (item == null) ? null : item.itemName;
        },
        delegate (string value) {
            Item item = GameManager.player.stats.inventory.GetItemByIndex(2);

            if (item != null) item.itemName = value;
        });

        BlackboardObject<int> playerWeapon0Ammo = new("PlayerWeapon0Ammo", () => {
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

        BlackboardObject<int> playerWeapon1Ammo = new("PlayerWeapon1Ammo", () => {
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

        BlackboardObject<int> playerWeapon2Ammo = new("PlayerWeapon2Ammo", () => {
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

        BlackboardObject<Transform> playerTransform = new("PlayerTransform", () =>
        {
            return GameManager.player.carInWorld.transform;
        },
        delegate (Transform value)
        {
            GameManager.player.carInWorld.transform.position = value.position;
            GameManager.player.carInWorld.transform.rotation = value.rotation;
        });

        BlackboardObject<Transform> myTransform = new("MyTransform", () =>
        {
            return transform;
        },
        delegate (Transform value)
        {
            transform.position = value.position;
            transform.rotation = value.rotation;
        });

        BlackboardObject<int> myHealth = new("MyHealth", () =>
        {
            return health; 
        },
        delegate (int value)
        {
            health = value;
        });

        BlackboardObject<int> myHealAmount = new("MyHealAmount", () =>
        {
            return healAmount;
        },
        delegate (int value)
        {
            healAmount = value;
        });

        // i give up
        BlackboardObject<Agent> me = new("MyAgent", () =>
        {
            return this;
        },
        delegate (Agent value)
        {
            Debug.LogWarning("Nothing will happen here! (MyAgent::Set)");
        });

        blackboard.Add(playerIsDead);
        blackboard.Add(playerHealth);
        blackboard.Add(iAmHealed);
        blackboard.Add(playerInRange);
        blackboard.Add(playerInSight);
        blackboard.Add(playerWeapon0Name);
        blackboard.Add(playerWeapon1Name);
        blackboard.Add(playerWeapon2Name);
        blackboard.Add(playerWeapon0Ammo);
        blackboard.Add(playerWeapon1Ammo);
        blackboard.Add(playerWeapon2Ammo);
        blackboard.Add(playerTransform);
        blackboard.Add(myTransform);
        blackboard.Add(myHealth);
        blackboard.Add(myHealAmount);
        blackboard.Add(me);
    }

    public void AddWeapon(Weapon weapon)
    {
        if (weapon == null)
        {
            Debug.LogWarning("Agent::AddWeapon - weapon is null");
            return;    
        }

        Debug.Log("Equipped agent " + name + "with weapon " + weapon.name);
        weapons.Add(weapon);
    }
    
    internal virtual void OnEvent(AIEventType evt)
    {

    }


    internal virtual void FixedUpdate()
    {
        Goal goal = HorribleTerribleHackyGoalPrioritiser();

        if (goal == null)
            return;

        if (!goal.Achieved(blackboard.ExtractWorldStateBooleans()) // we achieved something or...
        || actionPlan.Count == 0) // we achieved nothing
        {
            actionPlan = planner.Plan(blackboard, availableActions, goal);
        }
        else
        {
            Action action = actionPlan.Peek();

            if (action == null)
                Debug.LogError("NULL action somehow ended up in the action?!");
            else
            {
                ActionState state = action.Perform(blackboard);

                if (state == ActionState.Done)
                    actionPlan.Dequeue();
    
            }      
        }
    }

    internal virtual Goal HorribleTerribleHackyGoalPrioritiser()
    {
        Debug.LogError("The horrible terrible hacky goal prioritiser has not been implemented for this agent. This is a problem.");
        return null; 
    }
}