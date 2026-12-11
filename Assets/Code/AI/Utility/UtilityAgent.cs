//
// Utility system
// (c) 2026 starfrost
//

using System.Collections.Generic;
using UnityEngine;

class UtilityAgent : Agent
{
    private const string UTILITYSYSTEM_PATH = "AI/UtilitySystem";

    protected List<Motive> motives = new();

    // TODO: Create an INI file
    
    private Vector3 discoveryRadius;

    public void Start()
    {
        // is this a bad way of doing it 
        motives.Add(new HungerMotive());
        motives.Add(new ComfortMotive());
        motives.Add(new EnergyMotive());
        motives.Add(new BladderMotive());
        motives.Add(new FunMotive());
        motives.Add(new HygieneMotive());

        discoveryRadius = new Vector3(100, 100, 100);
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

    public List<MotiveAdvertiser> GetMotiveAdvertisersWithinRange()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, discoveryRadius);
        List<MotiveAdvertisers> advertisers = new(); 

        foreach (Collider collider in hitColliders)
        {
            MotiveAdvertiser motiveAdvertiser = collider.GetComponent<MotiveAdvertiser>();
            
            if (motiveAdvertiser != null)
            {
                // wahoo we found the MOtive Advertiser
                advertisers.Add(motiveAdvertiser);
            }
        }

        return advertisers;
    }

    public void FixedUpdate()
    {
        List<MotiveAdvertiser> advertisers = GetMotiveAdvertisersWithinRange();

        // the algorithm for determining what we will do:
        // * figure out our motives
        // * apply weighting based on each motive value relative to the agents' motive valeu
        // * use that to determine a random chance of what object we interact with
        // profit ????

        foreach (MotiveAdvertiser advertiser in advertisers)
        {
            
        }

    }
};