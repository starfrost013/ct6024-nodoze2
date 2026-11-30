using UnityEngine;

class AttackRocket : Attack
{
    /// <summary>
    /// the game object controlled by this attack 
    /// </summary>
    private GameObject gameObject;
    
    /// <summary>
    /// the rocket's target location
    /// </summary>
    internal Vector3 targetLocation;

    private const string ROCKET_PATH = "WeaponAmmo/WeaponRocketAmmo";

    enum AttackPhase
    {
        Idle = 0,
        Fire,
        Travelling,
        Miss,
        Hit,
    };

    private AttackPhase phase = AttackPhase.Idle;

    public override bool Load()
    {
        gameObject = AssetManager.LoadAsset<GameObject>(ROCKET_PATH);

        if (gameObject == null)
        {
            Debug.LogError("AttackRocket::Load - FAILED to load rocket model!!!");
            return false;
        }

        return true; 
    }

    public override void Execute()
    {
        if (gameObject == null)
            return;

        phase = AttackPhase.Fire;

        gameObject = GameObject.Instantiate(gameObject);
    }

    public override void FixedUpdate()
    {
        if (gameObject == null)
            return;    

        switch (phase)
        {
            case AttackPhase.Idle:
                break;
        }
    }
}