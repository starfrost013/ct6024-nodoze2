// GOAAAL
// Each goal type uses the sensors in roder to achieve itself.

using System.Collections.Generic;
using UnityEngine;

enum ActionState
{
    /// <summary>
    /// the pre-requisites fot this goal were not fulfilled
    /// </summary>
    NoPrerequisite = 0,

    /// <summary>
    /// The 
    /// </summary>
    Prerequisite = 1,

    /// <summary>
    /// this action is being performed
    /// </summary>
    Active = 2, 

    /// <summary>
    /// this action was completed an failed
    /// </summary>
    CompletedFail = 3,

    /// <summary>
    /// this action was completed successfully
    /// </summary>
    CompletedSuccessful = 4,
}

class Action
{
    protected ActionState state; 
    virtual protected int Priority => 1;    

    internal Dictionary<string, bool> preRequisites = new(); 
    internal Dictionary<string, bool> effects = new(); 

    /// <summary>
    /// Determines the pre-requisites of this goal
    /// </summary>
    /// <returns></returns>
    virtual public bool CheckPrerequisites(Blackboard board)
    {
        Debug.LogError("Catastrophic AI Planning Failure of Quasi-Biblical Proportions: OVERRIDE ACTION::CHECKPREREQUSITIES!");
        return false;
    }

    virtual public bool Perform(Blackboard board)
    {
        Debug.LogError("Catastrophic AI Planning Failure of Quasi-Biblical Proportions: OVERRIDE ACTION::PERFORM!");
        return false;
    }

    public ActionState GetGoalState() { return state; }

    public void SetState(ActionState state) { this.state = state; }

    virtual public float GetCost(Blackboard board)
    {
        Debug.LogError("Catastrophic AI Planning Failure of Quasi-Biblical Proportions: OVERRIDE ACTION::GETCOST!");
        return 0.0f;
    }
}
