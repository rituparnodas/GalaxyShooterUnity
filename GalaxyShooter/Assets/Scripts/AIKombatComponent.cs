using System.Collections;
using UnityEngine;

[System.Serializable]
public class FAIWeaponData
{
    public EWeaponType Type;
    public int AmmoCount;
    public Actor AmmoClass;
    public ParticleSystem MuzzleFX;
    public AudioClip MuzzleSFX;
}

[System.Serializable]
public struct FMuzzleData
{
    public GameObject[] LeftRocketLauncherMuzzle;
    public GameObject[] RightRocketLauncherMuzzle;
}

// TODO Refactor
public class AIKombatComponent : UObject
{
    [SerializeField] FAIWeaponData RocketLauncherWeaponData;

    [SerializeField]
    FMuzzleData MisileMuzzle = new FMuzzleData();


    AIController AIController;
    SpaceShip m_Player;
    AiBoss m_Owner;

    void Start()
    {
        m_Owner = GetComponent<AiBoss>();
        AIController = GetComponent<AIController>();
        if (AIController != null) 
        {
            m_Player = AIController.m_Player;
        }
    }

    void Update()
    {
        
    }

    public void ShotMisileOneByOne()
    {  
        StartCoroutine(DelayShootMisile());
    }

    IEnumerator DelayShootMisile()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject LM = MisileMuzzle.LeftRocketLauncherMuzzle[i];
            GameObject RM = MisileMuzzle.RightRocketLauncherMuzzle[i];

            SpawnRocket(LM);
            SpawnRocket(RM);

            yield return new WaitForSeconds(0.5f);
        }   
    }

    public void SpawnRocket(GameObject Muzzle)
    {
        TargetBullet Bullet = (TargetBullet)Instantiate(RocketLauncherWeaponData.AmmoClass, Muzzle.transform.position, Quaternion.LookRotation(Muzzle.transform.forward));
        if (Bullet != null)
        {
            Bullet.Owner = m_Owner;
            Bullet.SetTarget(m_Player.gameObject);
        }
    }


}
