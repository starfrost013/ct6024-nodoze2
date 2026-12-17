using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

//
// Util classes
//

class BlackboardObject<T>
{
    public BlackboardObject(string name, Func<T> get, Action<T> set = null)
    {
        this.name = name;
        this.getter = get;
        this.setter = set; 
    }

    // blackboard
    private Func<T> getter;

    private Action<T> setter;

    public T Get()
    {
        if (getter == null)
        {
            Debug.LogError("BlackboardObject::Get - HEY! This blackboard object IS POINTLESS!!!");
            return default(T);
        }
        else
            return getter();
    }

    public void Set(T value)
    {
        if (setter == null)
        {
            Debug.LogError("BlackboardObject::Set - This blackboard object doesn't actually have a setter");
            return;
        }
        else
            setter.Invoke(value);
    }

    public string name; // is this a good identiifer for a blackbord item ?? idk. Dictionaries are just hash tables internally
};

/// <summary>
/// Lets agents access certain variables of other agenst
/// </summary>
class Blackboard
{
    private Dictionary<string, object> _entries = new();

    internal Dictionary<string, object> entries
    {
        get { return _entries; }
        private set { _entries = value; } // to allow for automatic runtime initialisation of _entries 
    }

    public void Add<T>(BlackboardObject<T> blackboardObject)
    {
        if (blackboardObject == null)
        {
            Debug.Log("Blackboard::Add - the object does not exist");
            return; 
        }

        Debug.Log("Added blackboard object with name " + blackboardObject.name);

        entries.Add(blackboardObject.name, blackboardObject);
    }

    public void Remove<T>(BlackboardObject<T> blackboardObject)
    {
        if (blackboardObject == null)
        {
            Debug.Log("Blackboard::Remove - the object does not exist");
            return; 
        }
    
        if (!entries.Remove(blackboardObject.name)) // no need to return anything
            Debug.Log("Failed to remove blackboard object with name " + blackboardObject.name + " because it was never added in the first place!");
    }

    public BlackboardObject<T2> Get<T2>(string name)
    {
        foreach (var keyValues in entries)
        {
            if (keyValues.Key == name)
                return (BlackboardObject<T2>)(object)keyValues.Value; // guarnateed to succeed because we only add blackboard objects to the dictionary 
        }

        return null;
    }


    /// <summary>
    /// Extracts the subset of the blackboard that makes up boolean truth values about the world state in order to allow a single source of truth without duplicating state OR acting on the actual world stat eduring the GOAP planning process
    /// </summary>
    /// <returns>A dictionary<string, bool> with all boolean truth values within the current agent's blackboard</returns>
    public Dictionary<string, bool> ExtractWorldStateBooleans()
    {
        Dictionary<string, bool> state = new();

        foreach (var keyValues in entries)
        {
            if (keyValues.Value is BlackboardObject<bool> boolEntry)
                state[keyValues.Key] = boolEntry.Get();
        }

        return state; 
    }
};