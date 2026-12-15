//
// ND2 (Nodoze-2) UoG
// Version 1.0 (CT5010): © 2025-2026 NotDominoes Team 
// Version 2.0 (CT6024): © 2025-2027 Connor Hyde (starfrost)
//
// GoalPlanner.cs: GOAP orchestration

using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework.Internal;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// a goal plan node
/// </summary>
class GoalPlanNode
{
    internal GoalPlanNode parent { get; private set; } // is this needed?
    internal Action action { get; private set; } // action
    internal float runningCost { get; private set; }

    /// <summary>
    /// TODO: CREATE A DESCRIPTOR CLASS THAT CONVERTS THIS TO A BITFIELD !!! THIS IS VERY VERY VERY VERY VERY VERY VERY VERY VERY VERY VERY VERY INEFFICIENT!!
    /// </summary>
    internal Dictionary<string, bool> worldState { get; private set; }

    // should we have the world state here?

    public GoalPlanNode(GoalPlanNode parent, Action action, float runningCost, Dictionary<string, bool> worldState)
    {
        this.parent = parent;
        this.action = action;
        this.runningCost = runningCost;
        this.worldState = worldState;
    }
}
 
class GoalPlanner
{
    /// <summary>
    /// this is a stupid thing to reduce the amount of heap memory use
    /// </summary>
    private List<string> keysToRemove = new();
    private Dictionary<string, bool> keysToAdd = new();

    /// <summary>
    /// prevent the engine from crashing
    /// </summary>
    private int MAX_DEPTH = 100;

    private bool maxDepthReached = true; 

    /// <summary>
    /// Plan using the current blackboard
    /// </summary>
    /// <param name="blackboard">The blackboard ot plan from</param>
    internal Queue<Action> Plan(Blackboard blackboard, List<Action> availableActions, Goal goal)
    {
        // In the future it could be a hash se tor something. BUt we'll optimise later...
        List<Action> usableActions = new();

        foreach (Action action in availableActions)
        {
            if (action.CheckPrerequisites(blackboard))
                usableActions.Add(action);
        }

        List<GoalPlanNode> leaves = BuildPlanGraph(null, null, blackboard, availableActions, goal, 0);

        if (leaves == null 
        || leaves.Count == 0)
        {
            Debug.LogError("GOAP Action Planner did not find a plan...");    
            return null;
        }

        GoalPlanNode cheapest = null;

        foreach (GoalPlanNode leaf in leaves)
        {
            if (cheapest == null)
                cheapest = leaf;
            else
            {
                if (leaf.runningCost < cheapest.runningCost)
                    cheapest = leaf;
            }
        }

        List<Action> planList = new();
        GoalPlanNode currentNode = cheapest;

        // iterate in reverse over everything
        while (currentNode != null)
        {
            while (currentNode.action != null)
            {
                planList.Add(currentNode.action);
            }

            currentNode = currentNode.parent;
        }

        // reverse it, so it can go into a qeueue
        planList.Reverse();
        Queue<Action> result = new(planList);

        return result;
    }

    /// <summary>
    /// iterates through actions recursively until one is found
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="leavesList"></param>
    /// <param name="blackboard"></param>
    /// <param name="usableActions"></param>
    /// <param name="goal"></param>
    /// <returns></returns>
    private List<GoalPlanNode> BuildPlanGraph(GoalPlanNode parent, List<GoalPlanNode> leavesList, Blackboard blackboard, List<Action> usableActions, Goal goal, int depth)
    {
        if (maxDepthReached)
        {
            if (depth == 0)
                maxDepthReached = false;

            return null;
        }
        
        if (depth > MAX_DEPTH)
        {
            Debug.LogWarning("GoalPlanner::BuildPlanGraph: Maximum depth of " + depth + " reached!");
            maxDepthReached = true;    
        }


        Dictionary<string, bool> worldState = blackboard.ExtractWorldStateBooleans();

        GoalPlanNode root;

        if (parent == null)
            root = new(null, null, 0, worldState);
        else    
            root = parent;

        List<GoalPlanNode> leaves;

        if (leavesList == null)
            leaves = new();
        else
            leaves = leavesList;

        foreach (Action action in usableActions)
        {
            if (StatesMatch(action.preRequisites, root.worldState))
            {
                Dictionary<string, bool> worldStateToUse = worldState;
                float costToUse = action.GetCost(blackboard);

                if (parent != null)
                {
                    worldStateToUse = parent.worldState;
                    costToUse = parent.runningCost + costToUse;
                }

                Dictionary<string, bool> currentState = ApplyStateChange(worldStateToUse, action.effects);
                GoalPlanNode node = new(parent, action, costToUse, currentState);

                if (StatesMatch(goal.targetStates, currentState))
                    leaves.Add(node);
                else // give up on this action and build another set of actions
                {
                    List<Action> actionsAfterGivingUp = GiveUpOnAction(usableActions, action);

                    if (actionsAfterGivingUp.Count == 0)
                    {
                        maxDepthReached = true;
                        return leaves; // nothing to do
                    }

                    depth++;
                    leaves = BuildPlanGraph(node, leaves, blackboard, actionsAfterGivingUp, goal, depth);
                }
            }
        }

        return leaves; 
    }

    private List<Action> GiveUpOnAction(List<Action> actions, Action removeMe)
    {
        for (int i = 0; i < actions.Count; i++)
        {
            Action action = actions[i];

            if (action == removeMe)
            {
                actions.Remove(action);
                i--;
            }
        }

        return actions;
    }

    private Dictionary<string, bool> ApplyStateChange(Dictionary<string, bool> test, Dictionary<string, bool> change)
    {
        Dictionary<string, bool> finalState = test;

        foreach (var kv in change)
        {
            bool exists = false; 

            foreach (var kv2 in test)
            {
                if (kv2.Equals(kv))
                {
                    exists = true; 
                    keysToAdd.Add(kv.Key, kv.Value);
                    keysToRemove.Add(kv2.Key);
                    break;
                }
            }
        
            
            if (!exists)
                keysToAdd.Add(kv.Key, kv.Value);
        }

        foreach (string key in keysToRemove)
            finalState.Remove(key);

        foreach (var kv in keysToAdd)
            finalState.Add(kv.Key, kv.Value);

        keysToRemove.Clear();
        keysToAdd.Clear();
        
        return finalState;
    }

    private bool StatesMatch(Dictionary<string, bool> toTest, Dictionary<string, bool> target)
    {
        // immediately returns
        // O(n^2) DAMIMT !!!!
        foreach (var kv in toTest)
        {
            foreach (var kv2 in target)
            {
                if (kv.Value != kv2.Value)
                    return false; 
            }
        }

        return true;

    }
}