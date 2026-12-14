using System;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// Destruction derby enemy car coodinator
/// </summary>
class EnemyCarAgent : Agent
{
    /// <summary>
    /// This is the individual car that this enemy cat has
    /// </summary>
    private CarDead car;
    private List<CarAgentMoveAction> actions = new();

    [Flags]
    public enum CarAgentMoveType
    {
        None = 0,
        Forward = 1 << 0,
        SteerLeft = 1 << 2,
        SteerRight = 1 << 3,
        BrakeNormal = 1 << 4,
        Jump = 1 << 5,
        Boost = 1 << 6,
    }

    public struct CarAgentMoveAction
    {
        internal CarAgentMoveType type { get; private set; }
        internal int ticks;

        internal int lifetime;

        public CarAgentMoveAction(CarAgentMoveType type, int lifetime)
        {
            this.type = type;
            this.lifetime = lifetime; 
            this.ticks = 0;
        }
    }

    /// <summary>
    /// spawn this agent's car and go
    /// </summary>
    public void Spawn(GameObject carToInstantiate)
    {
        car = CarDead.GetUndeadCloneOfCar(carToInstantiate);
    }

    public void AddMovement(CarAgentMoveAction action)
    {
        actions.Add(action);
    }

    internal override void FixedUpdate()
    {
        base.FixedUpdate();

        List<CarAgentMoveAction> actionsToRemove = new();

        for (int i = 0; i < actions.Count; i++)
        {
            CarAgentMoveAction action = actions[i];

            if (action.ticks >= action.lifetime)
                actionsToRemove.Add(action);
            else
            {
                bool steerLeft = false, steerRight = false, accel = false, decel = false, jump = false;

                if (action.type.HasFlag(CarAgentMoveType.SteerLeft))
                    steerLeft = true;
                
                if (action.type.HasFlag(CarAgentMoveType.SteerRight))
                    steerRight = true;
                
                if (action.type.HasFlag(CarAgentMoveType.Forward))
                    accel = true;
                
                if (action.type.HasFlag(CarAgentMoveType.BrakeNormal))
                    decel = true;

                if (action.type.HasFlag(CarAgentMoveType.Jump))
                    jump = true;

                if (action.type.HasFlag(CarAgentMoveType.Boost))
                    Debug.Log("EnemyCarAgent::FixedUpdate - enemy cars can't move yet...");
                
                car.ApplyInputMove(accel, decel, steerLeft, steerRight);
                car.ApplyInputJump(jump);
            }

            action.ticks++; // increases by 1 above max in case where it is about to be removed, but this is ok
        }

        foreach (CarAgentMoveAction action in actionsToRemove)
            actions.Remove(action);
    }
}