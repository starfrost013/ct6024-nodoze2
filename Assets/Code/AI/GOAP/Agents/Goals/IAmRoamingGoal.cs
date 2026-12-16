using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// IAmRoamingGoal
/// 
/// A placeholder goal to use when there's nothing else to do. This goal is always achievable and will be used to make the agent roam around the environment.
/// </summary>
internal class IAmRoamingGoal : Goal
{
    internal override void Start()
    {
        
    }

    internal override bool Achieved(Dictionary<string, bool> worldState)
    {
        return true;
    }
}