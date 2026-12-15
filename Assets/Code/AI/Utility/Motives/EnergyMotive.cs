class EnergyMotive : Motive
{
    internal override void FixedUpdate(UtilityAgent agent)
    {
        ApplyValueChange(agent.energyDeclinePerTick); 
    }     
}