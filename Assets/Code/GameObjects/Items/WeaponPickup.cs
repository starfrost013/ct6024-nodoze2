using UnityEngine;

/// <summary>
/// A weapon pickup.
/// 
/// Only picks up weapon items because I messed up designing the item system...I might fix it laterr
/// </summary>
class WeaponPickup : MonoBehaviour
{
    /// <summary>
    /// filename
    /// </summary>
    [SerializeField, Tooltip("Resources/Weapons file to use")]
    internal string itemName; 

    private Weapon weapon;

    private SphereCollider sphereCollider; 

    void Start()
    {
        // Spawn an instance of the weapon prefab so we can pick up the weapon
        GameObject go = WeaponManager.GetWeaponObjectByName(itemName);
        weapon = go.GetComponent<Weapon>();

        sphereCollider = gameObject.AddComponent<SphereCollider>();
        sphereCollider.center = Vector3.zero;

        if (weapon.collisionRadius == 0.0f)
        {
            Debug.LogWarning("Weapon " + weapon.itemName + " doesn't have a collision radius set. Setting it to 1...");
            sphereCollider.radius = 1.0f;  
        }
        else
            sphereCollider.radius = weapon.collisionRadius;
            
        sphereCollider.isTrigger = true; 

        // child object
        GameObject.Instantiate(go, transform.position, transform.rotation, transform); // we don't care about this
    }

    void FixedUpdate()
    {
        // todo: make configurable?
        transform.localEulerAngles = transform.localEulerAngles + new Vector3(0, 2, 0); // spin around
    }

    void OnTriggerEnter(Collider other)
    {
        //todo: add a sound
        Debug.Log("Trigger entered");

        AudioManager.PlayAudioAtCameraPosition("Game_Pickup");

        if (weapon == null)
            Debug.LogWarning("WeaponPickup::OnTriggerEnter - weapon " + itemName + " doesn't exist...Add it to the Weapons folder...");
        else
            GameManager.player.stats.inventory.AddItem(weapon);
    }
}