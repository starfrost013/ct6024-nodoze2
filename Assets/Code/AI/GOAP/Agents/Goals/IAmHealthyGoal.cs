using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// PlayerKilledGoal
/// 
/// This goal is the blah balh...
/// </summary>
internal class IAmHealthyGoal : Goal
{
    public IAmHealthyGoal()
    {
        targetStates.Add("IAmHealed", true);
    }

    internal override bool Achieved(Dictionary<string, bool> worldState)
    {
        bool iAmHealed = worldState["IAmHealed"];

        return iAmHealed;
    }
}