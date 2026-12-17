
using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// Pursue action type.
/// 
/// The pursue action. They can't see you with their vision sensor so they have to find you 
/// </summary>
class PursueAction : Action
{
    /// <summary>
    /// move for a amx number of 9k frames
    /// </summary>
    private const int MAX_STEPS = 9000;

    private int inProgressTimer = 0;

    private bool started = false;

    public PursueAction()
    {
        preRequisites.Add("PlayerInSight", true);
        effects.Add("PlayerInSight", false);
    }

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

    public override float GetCost(Blackboard board)
    {
        BlackboardObject<int> myHealth = board.Get<int>("MyHealth");
        int health = myHealth.Get();

        if (health < 25)
            return (1.0f * (25 - health)); // rapidly scale below a health of 25, so that we can run away and heal   

        if (CheckPrerequisites(board))
        {
            // determine the distance of the player
            BlackboardObject<Transform> playerTransform = board.Get<Transform>("PlayerTransform");
            BlackboardObject<Transform> myTransform = board.Get<Transform>("MyTransform");

            float distance = Pathfinding.GetDistance(playerTransform.Get().position, myTransform.Get().position);

            return 1.0f + (distance / 100.0f); // scale the cost based on distance, in order to prioritize closer targets
        }
        else
        {
            return 10.0f; // high cost if we can't reach the player
        }   
    }

    public override ActionState Perform(Blackboard board)
    {
        EnemyCarAgent myAgent = board.Get<Agent>("MyAgent").Get() as EnemyCarAgent;
        BlackboardObject<Transform> myTransform = board.Get<Transform>("PlayerTransform");

        if (inProgressTimer >= MAX_STEPS)
            inProgressTimer = 0;

        inProgressTimer++;

        if (!started)
        {
            myAgent.target = myTransform.Get().position;
            state = ActionState.InProgress;
            started = true; 
            return state; 
        }

        if (started && myAgent.atTarget)
            state = ActionState.Done; // shouldn't ened to reset everything as this action is done
        else
            state = ActionState.InProgress;

        return state;
    }
}