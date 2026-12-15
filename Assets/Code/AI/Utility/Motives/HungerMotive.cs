

class HungerMotive : Motive
{
    internal override void FixedUpdate(UtilityAgent agent)
    {
        ApplyValueChange(agent.hungerDeclinePerTick); 
    }     
}