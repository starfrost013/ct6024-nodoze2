using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// PlayerKilledGoal
/// 
/// This goal is the blah balh...
/// </summary>
internal class PlayerKilledGoal : Goal
{  
    internal override void Start()
    {
        targetStates.Add("PlayerIsDead", true);
    }

    internal override bool Achieved(Dictionary<string, bool> worldState)
    {
        bool playerIsDead = worldState["PlayerIsDead"];

        return playerIsDead;
    }


}