// A weapon atack. Weapons use behaviour trees!

using UnityEngine;

public class Attack
{
    internal Weapon weapon;
    
    internal  bool active;

    /// <summary>
    /// Load the resources required for this attack
    /// </summary>
    virtual public bool Load() { return false; }

    /// <summary>
    /// Executes the attack
    /// </summary>
    virtual public void Execute() { active = true; }

    /// <summary>
    /// called from weapon::fixedupdate
    /// </summary>
    virtual public void FixedUpdate() { }

    virtual public void OnTriggerEnter(Collider other) { }

    virtual public void OnCollisionEnter(Collision other) { }

    // TODO: should gameobject management be in each attack, or in the attack class
}