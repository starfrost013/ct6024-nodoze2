
class ComfortMotive : Motive
{
    internal override void FixedUpdate(UtilityAgent agent)
    {
        ApplyValueChange(agent.comfortDeclinePerTick); 
    }   
}