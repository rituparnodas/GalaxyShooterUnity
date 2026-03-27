using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : Component, IObserver
{
    [SerializeField] float DefaultHealth = 100f;

    [Space(10)]
    [SerializeField] float CurrentHealth;
    private bool bIsDead;

    public UnityEvent<float> OnGettingHit = new UnityEvent<float>();

    public void OnNotify(params object[] param)
    {
        if (bIsDead) return;

        ECommands cmd = (ECommands)param[0];
        if (cmd.Equals(ECommands.EC_DAMAGE))
        {
            GameObject Obj = (GameObject)param[2];
            if (Obj != null)
            {
                if (Obj.Equals(gameObject))
                {
                    OnTakeDamage((float)param[1]);
                }
                else
                {

                }
            }            
        }
    }

    void Start()
    {
        bIsDead = false;
        CurrentHealth = DefaultHealth;    

        Subject.Instance?.AddObsever(this);
    }

    private void OnDestroy()
    {
        Subject.Instance?.RemoveObsever(this);
    }

    void Update()
    {
        
    }

    void OnTakeDamage(float Damage)
    {
        if (bIsDead) return;

        CurrentHealth = Mathf.Clamp(CurrentHealth - Damage, 0f, DefaultHealth);

        if (CurrentHealth <= 0f)
        {
            bIsDead = true;
            Subject.Instance?.Notify(ECommands.EC_DEAD, gameObject);

        }

        OnGettingHit?.Invoke(CurrentHealth);
        //Debug.Log(CurrentHealth + " CurrentHealth " + gameObject.transform.parent.name );
    }

    public bool GetIsDead()
    {
        return bIsDead;
    }

    public void Reset()
    {
        bIsDead = false;
        CurrentHealth = DefaultHealth;
    }
}
