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
    private List<CarAgentMoveAction> movements = new();
    internal Vector3 target = Vector3.negativeInfinity; // negative inifnity

    internal float targetStopDistance = 0.2f; // temp
    internal float steeringAngleDeadzone = 10.0f; // temp
    internal float maxMoveForwardAngle = 80.0f;

    internal bool atTarget = false;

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

    internal override void Start()
    {
        base.Start();
    }

    /// <summary>
    /// spawn this agent's car and go
    /// </summary>
    public void Spawn(GameObject carToInstantiate)
    {
        car = CarDead.GetUndeadCloneOfCar(carToInstantiate);

        availableActions.Add(new HealAction());
        availableActions.Add(new AttackAction());
        availableActions.Add(new PursueAction());
        availableActions.Add(new RoamAction());
    }

    public void AddMovement(CarAgentMoveAction action)
    {
        movements.Add(action);
    }

    /// <summary>
    /// for when eg roamaction wants us to move somewhere
    /// </summary>
    internal void ApplyMovementsToTarget()
    {
        // ignore height difference

        Vector3 noVertMyPos = new(car.transform.position.x, 0, car.transform.position.z);
        Vector3 noVertTargetPos = new(target.x, 0, target.z);

        Vector3 vectorToTarget = (noVertTargetPos - noVertMyPos);

        Vector3 direction = vectorToTarget.normalized;
        float distance = vectorToTarget.magnitude;
    
        atTarget = (distance <= targetStopDistance);
        Debug.Log("Distance " + distance + " Target SD " + targetStopDistance);

        CarAgentMoveType moveFlags = CarAgentMoveType.None;

        if (atTarget)
            return; // do nothing    
        else
        {
            atTarget = false;

            Vector3 noVertForward = new(transform.forward.x, 0, transform.forward.z);

            float angle = Vector3.SignedAngle(noVertForward, direction, Vector3.up);

            // TODO : detect when near wall...
            if (Mathf.Abs(angle) < maxMoveForwardAngle)
                moveFlags |= CarAgentMoveType.Forward;

            if (angle < -steeringAngleDeadzone)
                moveFlags |= CarAgentMoveType.SteerLeft;
            else if (angle > steeringAngleDeadzone)
                moveFlags |= CarAgentMoveType.SteerRight;

            CarAgentMoveAction action = new(moveFlags, 1);  

            movements.Add(action);
        } 
    }

    internal override Goal HorribleTerribleHackyGoalPrioritiser()
    {
        HealAction ohno = new();

        if (ohno.CheckPrerequisites(blackboard))
            return new IAmHealthyGoal();
        else
        {
            PursueAction pursue = new();
            if (pursue.CheckPrerequisites(blackboard))
                return new PlayerKilledGoal();
        }
        return new IAmRoamingGoal();
    }

    internal void Update()
    {
        ApplyMovementsToTarget();
    }

    internal override void FixedUpdate()
    {
        base.FixedUpdate();

        List<CarAgentMoveAction> actionsToRemove = new();

        for (int i = 0; i < movements.Count; i++)
        {
            CarAgentMoveAction action = movements[i];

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

            // its a struct so we need to write it back
            movements[i] = action;
        }

        foreach (CarAgentMoveAction action in actionsToRemove)
            movements.Remove(action);
    }
}