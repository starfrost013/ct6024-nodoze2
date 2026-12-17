using UnityEngine;

/// <summary>
/// A rocket ranged attack.
/// 
/// Todo: Make this a generic projectile ranged attack class ?!
/// </summary>
class AttackRocket : Attack
{
    /// <summary>
    /// the game object controlled by this attack 
    /// </summary>
    private GameObject gameObject;
    private GameObject gameObjectInWorld;

    /// <summary>
    /// load the config of this attack
    /// </summary>
    private TextAsset configAsset;

    private Vector3 targetDirection;

    internal float velocityTowardsTarget;
    
    internal int damage;

    internal int timeToLive;

    internal uint deathTimer;

    private const string ROCKET_PATH = "WeaponAmmo/WeaponRocketAmmo";

    enum AttackPhase
    {
        Idle = 0,
        Fire,
        Travelling,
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

        configAsset = AssetManager.LoadAsset<TextAsset>(ROCKET_PATH);

        ConfigParser.Parse(configAsset.text);

        bool success = float.TryParse(ConfigParser.GetValue("Tuning", "VelocityTowardsTarget"), out velocityTowardsTarget)
        | int.TryParse(ConfigParser.GetValue("Tuning", "Damage"), out damage)
        | int.TryParse(ConfigParser.GetValue("Tuning", "TimeToLive"), out timeToLive);
        if (!success)
        {
            Debug.LogError("AttackRocket::Load - Rocket configuration INI file was missing some tuning parameters...the weapon won't work!");
            return false;         
        }

        return true; 
    }

    public override void Execute()
    {
        Reset();
        base.Execute();

        if (gameObject == null)
            return;

        phase = AttackPhase.Fire;
    }

    private void Reset()
    {
        // opnly allow firing one rocket at once
        if (gameObjectInWorld == null)
            return;

        deathTimer = 0;

        GameObject.Destroy(gameObjectInWorld);
        gameObjectInWorld = null;
        phase = AttackPhase.Idle;
    }

    public override void FixedUpdate()
    {
        if (gameObject == null)
            return;    

        switch (phase)
        {
            case AttackPhase.Idle:
                break;
            case AttackPhase.Fire:
                gameObjectInWorld = GameObject.Instantiate(gameObject, GameManager.player.carInWorld.transform.position, Camera.main.transform.rotation);
                
                targetDirection = gameObject.transform.position;
                targetDirection.Normalize();
                
                phase = AttackPhase.Travelling;
                break;
            case AttackPhase.Travelling:
                gameObjectInWorld.transform.position += targetDirection * velocityTowardsTarget;
                
                if (deathTimer > timeToLive)
                {
                    Reset();
                    break;    
                }

                deathTimer++;

                break;
        }
    }

    public override void OnTriggerEnter(Collider other)
    {
        // TODO : BOMB EFFECT 

        // did it hit a car?
        Car car = other.gameObject.GetComponent<Car>();

        if (car != null)
        {
            Debug.Log("Hit a car");
            car.health -= damage;
        }
        
        Reset();
    }
}