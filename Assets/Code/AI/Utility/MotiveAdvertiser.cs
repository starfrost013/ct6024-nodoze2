using UnityEngine;

//
// "evil sim" boss
// This advertises a motive to it`
//
class MotiveAdvertiser : MonoBehaviour
{
    [SerializeField]
    internal MotiveType type;

    [SerializeField]
    internal int amount; 

    internal void Start()
    {
        if (amount < -100
        || amount > 100)
        {
            Debug.LogError("MotiveAdvertiser::Start - You set an invalld motion amount (must be between -100 and 100). This MotiveAdvertiser will be REMOVED " + amount);
            GameObject.Destroy(this);
        }
    }
}