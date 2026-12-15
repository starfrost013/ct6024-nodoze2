
/// <summary>
/// motive type used to allow configuration in editor
/// </summary>
/// 

enum MotiveType
{
    Fun,
    Hunger,
    Hygiene,
    Energy,
    Bladder,
    //don't need a social
    Comfort, //comfort may not be needed

    Random, // used when nothing is really needed
}; 

/// <summary>
/// MOTIVE
/// 
/// My utility sim tihng...has motives...
/// </summary>
class Motive
{
    protected virtual void EvaluateActions(UtilityAgent agent) { }

    private int value = 0;

    public int GetValue() { return value; }

    public void SetValue(int newValue)
    {
        if (newValue < -100)
            newValue = -100;

        else if (newValue > 100)
            newValue = 100;

        value = newValue; 
    }

    internal virtual void FixedUpdate(UtilityAgent agent) { }

    public void ApplyValueChange(int change)
    {
        value += change;

        if (value < -100)
            value = -100;
        else if (value > 100)
            value = 100;
    }
}