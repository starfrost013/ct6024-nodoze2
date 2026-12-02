using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Agent (October 1, 2026)
/// 
/// This is the base class for AI agents. An AI agent is an intelligent entity which has the capacity to make decisions based on a tree
/// </summary>
class Agent : MonoBehaviour
{
    private List<Sensor> sensors = new(); 

    protected Blackboard blackboard = new();

    /// <summary>
    /// evaluation of this is skipped if this is false, e.g. for not real shiz...
    /// </summary>
    protected bool active;

    protected GoalPlanner planner;


    internal virtual void Start()
    {
        AIManager.Add(this);
    }

    internal virtual void OnEvent(AIEventType evt)
    {

    }

    internal virtual void FixedUpdate()
    {
        
    }

    /// <summary>
    /// return the goal effects on the world state
    /// </summary>
    /// <returns></returns>
    internal virtual Goal GetGoal()
    {
        Debug.LogWarning("WARNING : NO GOALS");
        return new Goal(); // empty
    } 
}