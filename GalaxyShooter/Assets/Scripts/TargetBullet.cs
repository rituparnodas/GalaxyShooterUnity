using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public struct FTrajectoryControl
{
    public float CurrentTimeElapsed;

    public float MaxTime;

    public void ToggleUpperLimit()
    {

    }
}

// TODO Refactor
public class TargetBullet : Actor
{
    public GameObject TargetObject = null;
    public float FollowSpeed = 10.0f;
    public float NoTargetFollowSpeed = 100.0f;
    public float MinMisileSize = 0.02f;
    public float MaxMisileSize = 5f;
    public float MaxTargetSetDelay = 5f;
    public float RotationLerpSpeed = 2f;
    public float RotationLerpChangeMinDistance = 2000f;
    public float MaxRotationLerpSpeed = 5f;
    public bool bShouldChangeSize = true;

    public float Damage = 10f;
    [SerializeField] ParticleSystem TrailParticle = null;
    [SerializeField] ParticleSystem ImpactParticle = null;

    [SerializeField] AnimationCurve TrajectoryPath;

    public SpaceShip Owner = null;

    bool bTargetSet = false;
    bool bCanDestroy;
    float StartingDistance;

    void Start()
    {
        Invoke("SetCanDestroy", 0.1f);
    }



    // Update is called once per frame
    void Update()
    {
        if (TargetObject == null)
        {
            gameObject.transform.Translate(Vector3.forward * NoTargetFollowSpeed * Time.deltaTime);
        }
        else
        {
            Vector3 CurrentLocation = gameObject.transform.position;
            Vector3 TargetLocation = TargetObject.transform.position;

            float Distance = (TargetLocation - CurrentLocation).magnitude;

            if (bTargetSet)
            {
                Vector3 IntendDirection = (TargetLocation - CurrentLocation).normalized;

                // gameObject.transform.rotation = Quaternion.Lerp(gameObject.transform.rotation, NewRotation, Time.deltaTime * RotationLerpSpeed);

                Quaternion targetRotation = Quaternion.LookRotation(IntendDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, RotationLerpSpeed * Time.deltaTime);

                gameObject.transform.Translate(Vector3.forward * FollowSpeed * Time.deltaTime);
            }
            else
            {
                gameObject.transform.Translate(Vector3.forward * NoTargetFollowSpeed * Time.deltaTime);
            }

            float CurrentDistance = (CurrentLocation - Camera.main.transform.position).magnitude;

            float Alpha = (CurrentDistance / StartingDistance);

            if (bShouldChangeSize)
                gameObject.transform.localScale = Mathf.Lerp(MinMisileSize, MaxMisileSize, Alpha) * Vector3.one;


            if (Distance <= RotationLerpChangeMinDistance)
            {
                RotationLerpSpeed = Mathf.Lerp(RotationLerpSpeed, MaxRotationLerpSpeed, Time.deltaTime);
            }
        }
    }

    void Move()
    {
        if (TargetObject == null) return;

        Vector3 CurrentLocation = gameObject.transform.position;
        Vector3 TargetLocation = TargetObject.transform.position;

        float Distance = (TargetLocation - CurrentLocation).magnitude;
        float Alpha = Distance / StartingDistance;
    }

    void Rotate()
    {

    }

    void SetCanDestroy()
    {
        bCanDestroy = true;
    }

    public void SetTarget(GameObject NewTarget)
    {
        TargetObject = NewTarget;
        StartCoroutine(DelaySetTarget());
    }

    IEnumerator DelaySetTarget()
    {
        Vector3 DistanceVector = (TargetObject.transform.position - transform.position);
        //float Delay = DistanceVector.magnitude / 20f;
        float Delay = UnityEngine.Random.Range(MaxTargetSetDelay / 2f, MaxTargetSetDelay);

        StartingDistance = DistanceVector.magnitude;

        yield return new WaitForSeconds(Delay);

        bTargetSet = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (bCanDestroy)
        {
            FunctionLibrary.ApplyDamage(Damage, other);
            GameObject particle = FunctionLibrary.SpawnEmitterAtLocation(ImpactParticle, transform.position, Quaternion.identity, UnityEngine.Random.Range(10f, 15f));
            if (particle != null)
            {
                BulletBase HitBullet = other.gameObject.transform.root.GetComponent<BulletBase>();
                if (HitBullet == null)
                {
                    particle.transform.parent = other.transform;
                }
              
                Destroy(particle, 3f);
            }

            Destroy(gameObject);
        }
    }

    float GetValueFromCurve(float Time)
    {
        return TrajectoryPath.Evaluate(Time);
    }
}