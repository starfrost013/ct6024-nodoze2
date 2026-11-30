// A weapon atack. Weapons use behaviour trees!

using UnityEngine;

public class Attack
{
    internal Weapon weapon;
    
    /// <summary>
    /// Load the resources required for this attack
    /// </summary>
    virtual public bool Load() { return false; }

    /// <summary>
    /// Executes the attack
    /// </summary>
    virtual public void Execute() { }

    virtual public void FixedUpdate() { }

    // TODO: should gameobject management be in each attack, or in the attack class
}