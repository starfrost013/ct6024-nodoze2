//
// ND2 (Nodoze-2) UoG
// Version 1.0 (CT5010): © 2025-2026 NotDominoes Team 
// Version 2.0 (CT6024): © 2025-2027 Connor Hyde (starfrost)
//
// AttackAction.cs: The attack action

using UnityEngine;

class AttackAction : Action
{
    private int MINIMUM_ATTACK_DISTANCE = 100;
    private float distance;

    public override bool CheckPrerequisites(Blackboard board)
    { 
        distance = Pathfinding.GetDistance(board.Get<Transform>("PlayerTransform").Get().position, board.Get<Transform>("MyTransform").Get().position);

        return (distance <= MINIMUM_ATTACK_DISTANCE);
    }

    public override float GetCost(Blackboard board)
    {
        BlackboardObject<int> health = board.Get<int>("MyHealth");

        // slope slightly
        float cost = 3.0f + (0.01f * (MINIMUM_ATTACK_DISTANCE - distance));

        if (health.Get() < 30)
            cost += 3.0f + (0.5f * (30 - health.Get()));

        return cost; 
    }
}