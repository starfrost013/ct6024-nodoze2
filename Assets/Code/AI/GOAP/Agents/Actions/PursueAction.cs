
using UnityEngine;


/// <summary>
/// Pursue action type.
/// 
/// The pursue action. They can't see you with their vision sensor so they have to find you 
/// </summary>
class PursueAction : Action
{
    public override bool CheckPrerequisites(Blackboard board)
    {
        // determine the player's 
        BlackboardObject<Transform> playerTransform = board.Get<Transform>("PlayerTransform");
        BlackboardObject<Transform> myTransform = board.Get<Transform>("MyTransform");

        if (Pathfinding.CanWeReachSomewhere(playerTransform.Get().position, myTransform.Get().position))
        {
            return true;
        }

        return false; 
    }
}