using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Subject
{
    private static Subject instance;

    public static Subject Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new Subject();
            }
            return instance;
        }
    }


    private List<IObserver> Observers = new List<IObserver>();

    public void AddObsever(IObserver observer)
    {
        if (!Observers.Contains(observer))
        {
            Observers.Add(observer);
        }
    }

    public void RemoveObsever(IObserver observer)
    {
        if (!Observers.Contains(observer))
        {
            Observers.Remove(observer);
        }
    }

    public void Notify(params object[] objects)
    {
        foreach (IObserver observer in Observers)
        {
            observer.OnNotify(objects);
        }

        Debug.Log("Total " + Observers.Count);
    }

}
