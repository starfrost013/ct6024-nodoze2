class HygieneMotive : Motive
{
    internal override void FixedUpdate(UtilityAgent agent)
    {
        ApplyValueChange(agent.hygieneDeclinePerTick); 
    }      
}