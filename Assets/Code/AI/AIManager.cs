using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// AI Manager
/// Orchestrates and connects all GOAP / Behaviour Tree agent systems
/// </summary>

static class AIManager
{
    /// <summary>
    /// registered by the agent when it is created.
    /// This list is always accessed *by reference*, as c# uses reference types by default: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/reference-types
    /// </summary>
    
    public static List<Agent> agents { get; private set; } = new();


    /// <summary>
    /// The blackboard which enables agents to see part sof each other
    /// </summary>
    public static Blackboard blackboard = new(); 
    
    //
    // METHODS
    //

    public static bool Add(Agent agent)
    {
        if (agent == null)
        {
            Debug.LogError("AIManager::Add had a null agent ?!");
            goto error; 
        }

        agents.Add(agent);
        AIDebug.Add(agent.name);

        Debug.Log("AI Manager registered a new agent " + agent.name);
        return true; 
    error:
        return false; 
    }

    public static bool Remove(Agent agent)
    {
        if (agent == null)
        {
            Debug.LogError("AIManager::Remove: passed a null agent ?!");
            goto error;
        }

        if (!agents.Remove(agent))
        {
            Debug.LogError("AIManager::Remove: agent was not actually in the agent list");
            goto error; 
        }

        AIDebug.Remove(agent.name);

        Debug.Log("AI Manager removed the agent " + agent.name);
    
        return true; 
    error:
        return false;        
    }

    
    public static List<Agent> GetAgentsOfType<T>() where T : Agent
    {
        List<Agent> agents = new();

        foreach (Agent agent in agents)
        {
            if (agent is T)
                agents.Add(agent);

        }

        return agents; 
    }

    public static int GetNumAgentsOfType<T>() where T : Agent
    {
        int numAgentsOfType = 0;

        foreach (Agent agent in agents)
        {
            if (agent is T)
                numAgentsOfType++;
        }   

        return numAgentsOfType;
    }

    public static int GetNumAgentsExcludingType<T>() where T : Agent
    {
        int numAgentsExcludingType = 0;
        foreach (Agent agent in agents)
        {
            if (!(agent is T))
                numAgentsExcludingType++;
        }   
        return numAgentsExcludingType;
    }   

    public static void FireEvent(AIEventType evt)
    {
        foreach (Agent agent in agents)
        {
            agent.OnEvent(evt);
        }
    }
};