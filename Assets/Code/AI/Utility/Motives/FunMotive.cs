class FunMotive : Motive
{
    internal override void FixedUpdate(UtilityAgent agent)
    {
        ApplyValueChange(agent.funDeclinePerTick); 
    }     
}