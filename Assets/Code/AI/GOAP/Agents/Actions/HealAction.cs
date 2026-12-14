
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
}