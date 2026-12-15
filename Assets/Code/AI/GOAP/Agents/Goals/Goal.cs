using System.Collections.Generic;


/// <summary>
/// The "goal" is what our AI guy wants to do.
/// </summary>
class Goal
{
    private Dictionary<string, bool> _goals = new();

    internal Dictionary<string, bool> targetStates
    {
        get { return _goals; }
        set { _goals = value; } 
    }
    
    internal virtual void Start() { }

    internal virtual void Reset(Agent agent) { }
    internal virtual bool Achieved(Dictionary<string, bool> worldState) { return false; }
}