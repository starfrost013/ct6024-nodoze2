//
// ND2 (Nodoze-2) UoG
// Version 1.0 (CT5010): © 2025-2026 NotDominoes Team 
// Version 2.0 (CT6024): © 2025-2027 Connor Hyde (starfrost)
//
// GoalPlanner.cs: GOAP orchestration

using System.Collections.Generic;


/// <summary>
/// a goal plan node
/// </summary>
class GoalPlanNode
{
    internal GoalPlanNode parent { get; private set; } // is this needed?
    internal Action action { get; private set; } // action
    internal float runningCost { get; private set; }
    // should we have the world state here?

    public GoalPlanNode(GoalPlanNode parent, Action action, float runningCost)
    {
        this.parent = parent;
        this.action = action;
        this.runningCost = runningCost;
    }

}
 
class GoalPlanner
{
    /// <summary>
    /// Plan using the current blackboard
    /// </summary>
    /// <param name="blackboard">The blackboard ot plan from</param>
    internal void Plan(Blackboard blackboard)
    {
        Dictionary<string, bool> worldState = blackboard.ExtractWorldStateBooleans();
    }
}