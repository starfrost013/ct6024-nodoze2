
/// <summary>
/// Heal goal type.
/// 
/// The enemy cars try to increase their own health if it's too low. 
/// </summary>
class HealAction : Action
{
    public override bool CheckPrerequisites(Blackboard board)
    {
        BlackboardObject<int> health = board.Get<int>("MyHealth");
        return health.Get() < 25;
    }

    public override float GetCost(Blackboard board)
    {
        // scale with the cost of the "attack" action
        BlackboardObject<int> health = board.Get<int>("MyHealth");
        return (0.9f * ((health.Get() - 25)) / 2); // priorities above everything else at 1 health.
    }

    public override ActionState Perform(Blackboard board)
    {
        BlackboardObject<int> health = board.Get<int>("MyHealth");
        health.Set(health.Get() + board.Get<int>("MyHealAmount").Get());
        
        state = ActionState.Done;
        return state;
    }
}