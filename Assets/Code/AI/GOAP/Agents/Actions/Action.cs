// GOAAAL
// Each goal type uses the sensors in roder to achieve itself.

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The result of action::perform
/// </summary>
enum ActionState
{
    /// <summary>
    /// this action failed
    /// </summary>
    Failed = 0,

    /// <summary>
    /// call me again next frame
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// woo! we're one!
    /// </summary>
    Done = 2,
}

class Action
{
    virtual protected int Priority => 1;    

    internal Dictionary<string, bool> preRequisites = new(); 
    internal Dictionary<string, bool> effects = new(); 

    /// <summary>
    /// Indicates that this action is done
    /// </summary>
    internal ActionState state;
    
    /// <summary>
    /// Determines the pre-requisites of this goal
    /// </summary>
    /// <returns></returns>
    virtual public bool CheckPrerequisites(Blackboard board)
    {
        Debug.LogError("AI Planning: Uh oh: OVERRIDE ACTION::CHECKPREREQUSITIES!");
        return false;
    }

    virtual public ActionState Perform(Blackboard board)
    {
        Debug.LogError("AI Planning: Uh oh: OVERRIDE ACTION::PERFORM!");
        return ActionState.Failed;
    }

    virtual public float GetCost(Blackboard board)
    {
        Debug.LogError("AI Planning: Uh oh: OVERRIDE ACTION::GETCOST!");
        return 0.0f;
    }
}
