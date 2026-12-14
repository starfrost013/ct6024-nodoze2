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

    public override bool CheckPrerequisites(Blackboard board)
    { 
        if (Pathfinding.GetDistance(board.Get<Transform>("PlayerTransform").Get().position, board.Get<Transform>("MyTransform").Get().position) <= MINIMUM_ATTACK_DISTANCE)
        {
            return true;
        }  

        return false; 
    }
}