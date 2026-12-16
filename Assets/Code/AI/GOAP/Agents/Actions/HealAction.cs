
/// <summary>
/// Heal goal type.
/// 
/// The enemy cars try to increase their own health if it's too low. 
/// </summary>
class HealAction : Action
{
    public HealAction()
    {
        preRequisites.Add("IAmHealed", false);
        effects.Add("IAmHealed", true);
    }

    public override bool CheckPrerequisites(Blackboard board)
    {
        BlackboardObject<int> health = board.Get<int>("MyHealth");
        return health.Get() < 25;
    }

    public override float GetCost(Blackboard board)
    {
        // scale with the cost of the "attack" action
        BlackboardObject<int> health = board.Get<int>("MyHealth");

        int healthForCalc = health.Get() - 25;
        if (healthForCalc < 0)
            healthForCalc = 0;  

        return (0.9f * (healthForCalc / 2)); // priorities above everything else at 1 health.
    }

    public override ActionState Perform(Blackboard board)
    {
        BlackboardObject<int> health = board.Get<int>("MyHealth");
        health.Set(health.Get() + board.Get<int>("MyHealAmount").Get());
        
        state = ActionState.Done;
        return state;
    }
}