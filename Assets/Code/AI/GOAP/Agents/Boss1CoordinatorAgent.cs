using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


/// <summary>
/// GOAP Boss1 coordinator (Nov 12, 2026)
/// Finally implemented Nov 22, 2026
/// </summary>
class Boss1CoordinatorAgent : BossCoordinatorAgent
{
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
    private List<EnemyCarAgent> enemyCars = new();
    private int nextCarToSpawn = 0;
    private Timer spawnPhaseTimer = new();
    protected override string BossCoordinatorConfigPath => "Races/Boss1Coordinator";

    internal override void Start()
    {
        base.Start();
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
                carAgent.health = 100;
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