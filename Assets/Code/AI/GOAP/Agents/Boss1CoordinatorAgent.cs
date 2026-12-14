using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


/// <summary>
/// GOAP Boss1 coordinator (Nov 12, 2026)
/// Finally implemented Nov 22, 2026
/// </summary>
class Boss1CoordinatorAgent : Agent
{
    /// <summary>
    /// the internal coordinator structure that holds the data that is used to coordinate the wreckfest style agents
    /// </summary>
    internal struct BossCoordinator
    {
        internal int maxNumOfCars;
        internal int carSpawnTime;
        internal int numOfPickups;
        internal int numPickupsPerPhase;
        internal Vector3 pickupRadius;
        internal int enemyCarWeaponCount;
        internal float targetStopDistance;
        internal float steeringAngleDeadzone;
        internal float maxMoveForwardAngle;
    };

    enum BossPhase
    {
        Spawn,
        Phase1,
        Phase2,
        Phase3,
        Phase4,
        Beaten, 
    };
    
    private BossPhase phase = BossPhase.Spawn; 
    private BossCoordinator coordinator = new();
    private List<EnemyCarAgent> enemyCars = new();
    private int nextCarToSpawn = 0;
    private Timer spawnPhaseTimer = new();
    private const string BOSS_COORDINATOR_CONFIG_PATH = "Races/Boss1Coordinator";
    private TextAsset bossCoordinatorText = null;

    internal override void Start()
    {
        base.Start();
        LoadConfig();
    }

    private void LoadConfig()
    {
        bossCoordinatorText = AssetManager.LoadAsset<TextAsset>(BOSS_COORDINATOR_CONFIG_PATH);

        ConfigParser.Parse(bossCoordinatorText.text);

        bool success = int.TryParse(ConfigParser.GetValue("Spawn", "NumOfCars"), out coordinator.maxNumOfCars)
        | int.TryParse(ConfigParser.GetValue("Spawn", "CarSpawnTime"), out coordinator.carSpawnTime)
        | int.TryParse(ConfigParser.GetValue("Spawn", "NumOfPickups"), out coordinator.numOfPickups)
        | int.TryParse(ConfigParser.GetValue("Spawn", "NumPickupsPerPhase"), out coordinator.numPickupsPerPhase)
        | int.TryParse(ConfigParser.GetValue("Spawn", "HealAmount"), out healAmount)
        | float.TryParse(ConfigParser.GetValue("Spawn", "PickupRadiusX"), out coordinator.pickupRadius.x)
        | float.TryParse(ConfigParser.GetValue("Spawn", "PickupRadiusY"), out coordinator.pickupRadius.y)
        | float.TryParse(ConfigParser.GetValue("Spawn", "PickupRadiusZ"), out coordinator.pickupRadius.z)
        | int.TryParse(ConfigParser.GetValue("Spawn", "EnemyCarWeaponCount"), out coordinator.enemyCarWeaponCount)
        | float.TryParse(ConfigParser.GetValue("Behaviour", "TargetStopDistance"), out coordinator.targetStopDistance)
        | float.TryParse(ConfigParser.GetValue("Behaviour", "SteeringAngleDeadzone"), out coordinator.steeringAngleDeadzone)
        | float.TryParse(ConfigParser.GetValue("Behaviour", "MaxMoveForwardAngle"), out coordinator.maxMoveForwardAngle);
        
        if (coordinator.enemyCarWeaponCount > 0)
        {
            for (int i = 0; i < coordinator.enemyCarWeaponCount; i++)
            {
                string enemyWeaponNext = ConfigParser.GetValue("Weapon", "EnemyCarWeapon " + i);

                if (string.IsNullOrWhiteSpace(enemyWeaponNext))
                    Debug.LogError("Boss1CoordinatorAgent::LoadConfig - Weapon# " + enemyWeaponNext + " isn't defined...");
                else
                {
                    Weapon weapon = WeaponManager.GetWeaponByName(enemyWeaponNext);

                    if (weapon == null)
                        Debug.LogError("Boss1CoordinatorAgent::LoadConfig - Weapon# " + enemyWeaponNext + " (" + enemyWeaponNext + ")" + " does not exist...");
                    else
                        weapons.Add(weapon);
                }

            }
        }

        if (!success)
            Debug.LogWarning("Boss1CoordinatorAgent::LoadConfig - failed to load some parameters! Maybe it doesn't matter");
        
        Debug.Log("Spawning pickups...");

        for (int i = 0; i < coordinator.numOfPickups; i++)
        {
            Vector3 newPos = transform.position + new Vector3(Random.Range(-1.0f, 1.0f) * coordinator.pickupRadius.x, 
            Random.Range(-1.0f, 1.0f) * coordinator.pickupRadius.y,
            Random.Range(-1.0f, 1.0f) * coordinator.pickupRadius.z);

            // shouldn't need a manager
            GameObject go = new("PickupContainer " + i);
            go.transform.position = newPos;
            
            WeaponPickup pickup = go.AddComponent<WeaponPickup>();
            pickup.itemName = "Rocket Launcher";
        }
    }

    /// <summary>
    /// handle the GOAP spawn phase
    /// </summary>
    private void HandleSpawnPhase()
    {        
        Debug.Log("Spawning enemy cars...");
        
        if (!spawnPhaseTimer.HasStarted())
            spawnPhaseTimer.Start(coordinator.carSpawnTime);
        else
        {
           if ((spawnPhaseTimer.GetElapsedTime() > coordinator.carSpawnTime * ((float)nextCarToSpawn) / (float)coordinator.maxNumOfCars)
            && nextCarToSpawn < coordinator.maxNumOfCars)
            {
                GameObject go = new("AgentContainer");
                EnemyCarAgent carAgent = go.AddComponent<EnemyCarAgent>();
                enemyCars.Add(carAgent);
                carAgent.Spawn(GameManager.player.carInWorld.transform.gameObject);

                Debug.Log("Spawned enemy car #" + nextCarToSpawn);

                nextCarToSpawn++; // insane hack

                // add the weapons. use our weapon list as the master list to add all enemy weapons
                foreach (Weapon weapon in weapons)
                    carAgent.AddWeapon(weapon);

                carAgent.targetStopDistance = coordinator.targetStopDistance;
                carAgent.steeringAngleDeadzone = coordinator.steeringAngleDeadzone;
            }
            
        }

        if (spawnPhaseTimer.IsDone())
            phase = BossPhase.Phase1;
    }

    internal override void FixedUpdate()
    {
        switch (phase)
        {
            case BossPhase.Spawn:
                HandleSpawnPhase();
                break;
        }
    }
}