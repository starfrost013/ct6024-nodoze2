using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Roam action type.
/// 
/// The roam action. Not much to do...
/// </summary>

class RoamAction : Action
{
    private NavMeshPath currentPath = null;
    private int currentPathIndex = 0;
    private Vector3 finalPosition;

    public RoamAction()
    {
        preRequisites.Add("PlayerInSight", false);
    }

    public override bool CheckPrerequisites(Blackboard board)
    {
        return true; // temp
    }

    public override float GetCost(Blackboard board)
    {
        return 1.0f; // low cost, so that we can roam around when nothing else is happening
    }

    public override ActionState Perform(Blackboard board)
    {
        // pick a random location to roam to

        Vector3 randomDirection = Random.insideUnitSphere * 100f; // roam within a radius of 100 units from here
        Transform myTransform = board.Get<Transform>("MyPosition").Get();
        EnemyCarAgent myAgent = board.Get<Agent>("MyAgent").Get() as EnemyCarAgent;

        if (currentPath == null)
        {
            currentPath = Pathfinding.CalculatePath(board.Get<Transform>("MyPosition").Get().position, board.Get<Transform>("myPosition").Get().position + randomDirection);

            if (currentPath.corners.Length > 1)
                currentPathIndex = 1;
            else
            {
                Debug.Log("RoamAction::Perform - Nothing to do!");
                state = ActionState.Done;
                return state;
            }

            finalPosition = currentPath.corners[currentPath.corners.Length - 1];
            myAgent.target = currentPath.corners[0];
            
            state = ActionState.InProgress;
            return state; 
        }

        if (currentPathIndex < currentPath.corners.Length)
        {
            Vector3 targetPosition = currentPath.corners[currentPathIndex];
            Vector3 direction = (targetPosition - myTransform.position).normalized;
            float distance = Vector3.Distance(myTransform.position, targetPosition);

            if (myAgent.atTarget)
                currentPathIndex++;
            else
            {
                // TEMPORARY code until we figure out how to plug this into the fucking physics engine
                
                myTransform.position += direction * Time.deltaTime * 2f; // move at a speed of 2 units per second
                myAgent.target = currentPath.corners[currentPathIndex];
            }
            
            state = ActionState.InProgress;
            return state;
        }

        state = ActionState.Done;  // todo : change this to an ENUM!!
        return state;
    }
}