//
// Utility system
// (c) 2026 starfrost 
//

using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

class UtilityAgent : Agent
{
    /// <summary>
    /// TODO: sPLI
    /// </summary>
    private const string UTILITYSYSTEM_PATH = "AI/UtilitySystem";
    private const int NUM_MOTIVES = 6; // ugh this sucks but is better than iterating through a list or hashtable of motives

    protected HungerMotive hunger = new();
    protected ComfortMotive comfort = new();
    protected EnergyMotive energy = new();
    protected BladderMotive bladder = new();
    protected FunMotive fun = new();
    protected HygieneMotive hygiene = new();

    enum UtilityPhase
    { 
        Find,
        Move,
        Use,
    }

    // TODO: Create an INI file

    public float discoveryRadius = 100;

    public float activationRadius = 0.3f;

    private MotiveAdvertiser lastTarget;
    private MotiveAdvertiser currentTarget; 

    public AnimationCurve hungerUrgency;
    public AnimationCurve comfortUrgency;
    public AnimationCurve energyUrgency;
    public AnimationCurve bladderUrgency;
    public AnimationCurve funUrgency;
    public AnimationCurve hygieneUrgency;

    /// <summary>
    /// uyeah
    /// </summary>
    public float speedPerTick = 0.3f;

    public int hungerDeclinePerTick;
    public int comfortDeclinePerTick;
    public int energyDeclinePerTick;
    public int bladderDeclinePerTick;
    public int funDeclinePerTick;
    public int hygieneDeclinePerTick;

    public int useTimeMs = 1500;

    private Timer useTimer = new(); 

    private UtilityPhase phase; 

    public List<MotiveAdvertiser> GetMotiveAdvertisersWithinRange()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, discoveryRadius);
        List<MotiveAdvertiser> advertisers = new(); 

        foreach (Collider collider in hitColliders)
        {
            MotiveAdvertiser motiveAdvertiser = collider.gameObject.GetComponent<MotiveAdvertiser>();
            
            if (motiveAdvertiser != null)
            {
                // wahoo we found the MOtive Advertiser
                advertisers.Add(motiveAdvertiser);
            }
        }

        return advertisers;
    }

    private MotiveAdvertiser GetRandomAdvertiser(List<MotiveAdvertiser> advertisers)
    {
        if (advertisers.Count == 0)
        {
            Debug.LogWarning("UtilityAgent::GetRandomAdvertiser failed because there are no advertisers");
            return null;
        }

        // just do something random
        int random = Random.Range(0, advertisers.Count);
        return advertisers[random];
    }

    private MotiveAdvertiser GetNextAction()
    {
        List<MotiveAdvertiser> advertisers = GetMotiveAdvertisersWithinRange();
        MotiveType selectedAdvertiserType;

        // the algorithm for determining what we will do:
        // * figure out our motives
        // * apply weighting based on each motive value relative to the agents' motive valeu
        // * use that to determine a random chance of what object we interact with
        // profit ????

        // normalise to be from 0-200

        // apply a curve to teh weight. The lower the weight is the more urgent the need.
        
        // get a value between 0 and 2
        float hungerWeight = hungerUrgency.Evaluate(((float)hunger.GetValue() ) / 100.0f) + 1;
        float bladderWeight = bladderUrgency.Evaluate(((float)bladder.GetValue()) / 100.0f) + 1;
        float comfortWeight = comfortUrgency.Evaluate(((float)comfort.GetValue()) / 100.0f) + 1;
        float energyWeight = energyUrgency.Evaluate(((float)energy.GetValue()) / 100.0f) + 1;
        float funWeight = funUrgency.Evaluate(((float)fun.GetValue()) / 100.0f) + 1;
        float hygieneWeight = hygieneUrgency.Evaluate(((float)hygiene.GetValue()) / 100.0f) + 1;

        // normalise
        hungerWeight /= 2;
        bladderWeight /= 2;
        comfortWeight /= 2;
        energyWeight /= 2;
        funWeight /= 2;
        hygieneWeight /= 2;

        float hungerRand = Random.Range(0, 1);
        
        if (hungerRand < hungerWeight)
        {
            selectedAdvertiserType = MotiveType.Hunger;
            goto DetermineAdvertisers;
        }

        float bladderRand = Random.Range(0, 1);
        
        if (bladderRand < bladderWeight)
        {
            selectedAdvertiserType = MotiveType.Bladder;
            goto DetermineAdvertisers;
        }

        float comfortRand = Random.Range(0, 1);
        
        if (comfortRand < comfortWeight)
        {
            selectedAdvertiserType = MotiveType.Comfort;
            goto DetermineAdvertisers;
        }

        float energyRand = Random.Range(0, 1);
        
        if (energyRand < energyWeight)
        {
            selectedAdvertiserType = MotiveType.Energy;
            goto DetermineAdvertisers;
        }

        float funRand = Random.Range(0, 1);
        
        if (funRand < funWeight)
        {
            selectedAdvertiserType = MotiveType.Fun;
            goto DetermineAdvertisers;
        }

        float hygieneRand = Random.Range(0, 1);
        
        if (hygieneRand < hygieneWeight)
        {
            selectedAdvertiserType = MotiveType.Hygiene;
            goto DetermineAdvertisers;
        }

        selectedAdvertiserType = MotiveType.Random;

    DetermineAdvertisers:
        if (selectedAdvertiserType == MotiveType.Random)
        {
            // just do something random
            return GetRandomAdvertiser(advertisers);
        }
        else
        {
            // todo : weight this
            int maxAmount = 0;
            MotiveAdvertiser candidate = null; 
            
            // scan all of our advertisers that offer the motive type we want to see if there is enough
            foreach (MotiveAdvertiser advertiser in advertisers)
            {
                if (advertiser.type == selectedAdvertiserType
                && advertiser.amount > maxAmount
                && advertiser != lastTarget)
                {
                    candidate = advertiser;
                    maxAmount = advertiser.amount; 
                }
            }

            if (candidate == null)
                return GetRandomAdvertiser(advertisers);

            return candidate;
        }
    }

    internal override void FixedUpdate()
    {
        hunger.FixedUpdate(this);
        bladder.FixedUpdate(this);
        fun.FixedUpdate(this);
        comfort.FixedUpdate(this);
        hygiene.FixedUpdate(this);
        energy.FixedUpdate(this);

        switch (phase)
        {
            case UtilityPhase.Find:
                currentTarget = GetNextAction();

                if (currentTarget != null)
                    phase = UtilityPhase.Move;

                break;
            case UtilityPhase.Move:
                Vector3 distance = currentTarget.transform.position - transform.position;
                Vector3 direction = distance.normalized;

                // move at the stated speed towards the object
                transform.position += direction * speedPerTick;
                transform.localRotation = Quaternion.LookRotation(direction);

                if (distance.magnitude < activationRadius)
                {
                    switch (currentTarget.type)
                    {
                        case MotiveType.Hunger:
                            Debug.Log("Hunger was increased by " + currentTarget.amount);
                            hunger.ApplyValueChange(currentTarget.amount);
                            break;
                        case MotiveType.Comfort:
                            Debug.Log("Comfort was increased by " + currentTarget.amount);
                            comfort.ApplyValueChange(currentTarget.amount);
                            break;
                        case MotiveType.Energy:
                            Debug.Log("Energy was increased by " + currentTarget.amount);
                            energy.ApplyValueChange(currentTarget.amount);
                            break;
                        case MotiveType.Hygiene:
                            Debug.Log("Hygiene was increased by " + currentTarget.amount);
                            hygiene.ApplyValueChange(currentTarget.amount);
                            break;
                        case MotiveType.Bladder:
                            Debug.Log("Bladder was increased by " + currentTarget.amount);
                            bladder.ApplyValueChange(currentTarget.amount);
                            break;
                        case MotiveType.Fun:
                            Debug.Log("Fun was increased by " + currentTarget.amount);
                            fun.ApplyValueChange(currentTarget.amount);
                            break;
                    }

                    lastTarget = currentTarget;
                    phase = UtilityPhase.Use;
                    useTimer.Start(useTimeMs);
                }

                break;
            case UtilityPhase.Use:
                if (useTimer.IsDone())
                {
                    useTimer.Reset();
                    phase = UtilityPhase.Find; // fin the next thing that we ened to do
                }
                break;
        }


    }
};