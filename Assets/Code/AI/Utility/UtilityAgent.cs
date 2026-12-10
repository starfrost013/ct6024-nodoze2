//
// Utility system
// (c) 2026 starfrost
//


using UnityEngine;

class UtilityAgent : Agent
{
    private const string UTILITYSYSTEM_PATH = "AI/UtilitySystem";
    
    protected List<Motive> motives = new();

    // TODO: Create an INI file

    public void Start()
    {
        // is this a bad way of doing it 
        motives.Add(new HungerMotive());
        motives.Add(new ComfortMotive());
        motives.Add(new EnergyMotive());
        motives.Add(new BladderMotive());
        motives.Add(new FunMotive());
        motives.Add(new HygieneMotive());
    }

    public void AddMotive(Motive motive)
    {
        if (motive == null)
        {
            Debug.LogError("UtilityAgent::AddMotive - Motive is NULL!");
            return;         
        }

        motives.Add(motive);
    }

    public void FixedUpdate()
    {
        
    }
};