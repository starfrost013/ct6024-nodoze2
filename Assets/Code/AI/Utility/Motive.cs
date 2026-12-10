
/// <summary>
/// motive type used to allow configuration in editor
/// </summary>
enum MotiveType
{
    Fun,
    Hunger,
    Hygiene,
    Energy,
    Bladder,
    //don't need a social
    Comfort, //comfort may not be needed
}; 

/// <summary>
/// MOTIVE
/// 
/// My utility sim tihng...has motives...
/// </summary>
class Motive
{
    protected virtual void EvaluateActions(UtilityAgent agent) { }
}