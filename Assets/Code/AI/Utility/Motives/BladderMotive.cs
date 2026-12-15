
class BladderMotive : Motive
{
    internal override void FixedUpdate(UtilityAgent agent)
    {
        ApplyValueChange(agent.bladderDeclinePerTick); 
    }
}