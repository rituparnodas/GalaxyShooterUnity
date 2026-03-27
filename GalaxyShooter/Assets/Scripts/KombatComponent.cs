using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;


public enum EWeaponType
{
    EWT_PROJECTILE,
    EWT_RIFLE,
    EWT_PLASMA_BALL
}

[System.Serializable]
public class FWeaponData
{
    public EWeaponType Type;
    public int AmmoCount;
    public Actor AmmoClass;
    public GameObject UIRef;
    public GameObject UIRefFilled;
    public ParticleSystem MuzzleFX;
    public AudioClip MuzzleSFX;
}

[System.Serializable]
public class FKombatSeasonalData
{
    public EWeaponType Type;
    public float CooldownPercent;
}

// TODO Refactor
public class KombatComponent : Component
{
    [SerializeField] FWeaponData LMGWeaponData;
    [SerializeField] FWeaponData RocketWeaponData;

    public GameObject[] LeftGun = null;
    public GameObject[] RightGun = null;
    public GameObject RocketLauncher = null;

    public Dictionary<string, FWeaponData> WeaponSetup = new Dictionary<string, FWeaponData>();
    public float FireDelay = 0.3f;
    public float RocketLauncherCooldown = 2f;
    public float RocketLauncherTrackRange = 10000f;
    public int MaxLauncherFireCountPerDelay = 5;
    public Vector3 AITargetOffset = new Vector3(0f, 0f, 0.233f);
    public Vector2 CrosshairPosition = new Vector2(0.5f, 0.3333f);
    public string CrosshairWidgetName = "Crosshair";
    public Transform CrosshairComponent;
    public bool bIsAIKombat = false;

    private float currentRocketLauncherCooldown = 0;
    private bool isRocketLauncherInCooldown = false;
    private int currentRocketLauncherFireCount = 0;
    private string currentWeaponID;

    private GameObject aiTarget;
    SpaceShip m_SpaceShip = null;

    void Start()
    {
        m_SpaceShip = GetComponent<SpaceShip>();

        Invoke("DelayFirstUpdate", 0.5f);

        // Find crosshair component
        CrosshairComponent = GameObject.Find(CrosshairWidgetName)?.transform;

        // Initialize spaceships and other objects here...
    }

    void Update()
    {
        if (!bIsAIKombat)
        {
            // Only For UI Update (Showing Ammo Count And Not Required For AI)
            if (isRocketLauncherInCooldown)
            {
                FKombatSeasonalData data = new FKombatSeasonalData
                {
                    CooldownPercent = currentRocketLauncherCooldown / RocketLauncherCooldown
                };
                // Broadcast data here...
            }
        }
    }

    void DelayFirstUpdate()
    {
        foreach (var weaponData in WeaponSetup.Values)
        {
            // Broadcast weapon data here...
        }
    }

    public void AddAmmo(int amount, string id)
    {
        if (WeaponSetup.TryGetValue(id, out var data))
        {
            data.AmmoCount += amount;
            // Log and broadcast updated weapon data
            Debug.Log($"Added Ammo {amount}, Total {data.AmmoCount}");
            // Broadcast weapon data here...
        }
        else
        {
            Debug.LogError("Unable to find selected WeaponType while adding ammo");
        }
    }

    public int GetAmmoCount(string id)
    {
        return WeaponSetup.TryGetValue(id, out var data) ? data.AmmoCount : -1;
    }

    public GameObject GetUIRef(string id)
    {
        return WeaponSetup.TryGetValue(id, out var data) ? data.UIRef : null;
    }

    public GameObject GetFilledUIRef(string id)
    {
        return WeaponSetup.TryGetValue(id, out var data) ? data.UIRefFilled : null;
    }

    public string GetCurrentWeaponID()
    {
        return currentWeaponID;
    }

    public bool GetIsRocketLauncherInCooldown()
    {
        return isRocketLauncherInCooldown;
    }

    public float GetRocketLauncherCooldownPercent()
    {
        return isRocketLauncherInCooldown ? currentRocketLauncherCooldown / RocketLauncherCooldown : 0f;
    }

    public void ResetRocketLauncherInCooldown()
    {
        isRocketLauncherInCooldown = false;
        currentRocketLauncherFireCount = 0;
    }

    public void Fire(string id)
    {
        currentWeaponID = id;
        if (id == "Rifle")
        {
            InvokeRepeating(nameof(FireRifle), 0.01f, FireDelay);
        }
        else if (id == "Projectile")
        {
            FireRocketLauncher();
        }
    }

    public void StopFire(string id)
    {
        if (id == "Rifle")
        {
            CancelInvoke(nameof(FireRifle));
            
            // Deactivate muzzle effects
        }
    }

    public bool GetIsAIKombat()
    {
        return bIsAIKombat;
    }

    public Transform GetWidgetComponent()
    {
        return GameObject.Find(CrosshairWidgetName)?.transform;
    }

    Vector3 GetDirectionUnderCrosshair()
    {
        // If nothing is hit, return the default direction
        return (Camera.main.transform.forward);
    }

    private void FireRifle()
    {
        // Add rifle firing logic here...

        for (int i = 0; i < LeftGun.Length; i++)
        {
            GameObject item = LeftGun[i];
            if (item != null)
            {
                BulletBase Bullet = (BulletBase)Instantiate(LMGWeaponData.AmmoClass, item.transform.position, Quaternion.LookRotation(GetDirectionUnderCrosshair()));
                if (Bullet != null)
                {
                    Bullet.Owner = m_SpaceShip;
                    Bullet.AddVelocityOffset(m_SpaceShip.GetComponent<Rigidbody>().linearVelocity);
                }
            }
        }

        for (int i = 0; i < RightGun.Length; i++)
        {
            GameObject item = RightGun[i];
            if (item != null)
            {
                BulletBase Bullet = (BulletBase)Instantiate(LMGWeaponData.AmmoClass, item.transform.position, Quaternion.LookRotation(GetDirectionUnderCrosshair()));
                if (Bullet != null)
                {
                    Bullet.Owner = m_SpaceShip;
                    Bullet.AddVelocityOffset(m_SpaceShip.GetComponent<Rigidbody>().linearVelocity);
                }
            }
        }

        

    }

    private void FireRocketLauncher()
    {
        // ToDo Spawn A Projectile
        // TODO Set A Target For The Spawned Projectile
        // TODO Make To Follow The Projectile Around The Target



        GameObject Target = FindRocketTarget();

        // Add rocket launcher firing logic here...
        Debug.Log("Firing RocketLauncher");
        if (RocketLauncher != null)
        {
            TargetBullet Bullet = (TargetBullet)Instantiate(RocketWeaponData.AmmoClass, RocketLauncher.transform.position, Quaternion.LookRotation(Camera.main.transform.forward));
            if (Bullet != null)
            {
                Bullet.Owner = m_SpaceShip;
                Bullet.SetTarget(Target);
            }
        }
    }

    private bool UpdateAmmo(string id)
    {
        if (WeaponSetup.TryGetValue(id, out var data))
        {
            if (data.AmmoCount > 0)
            {
                data.AmmoCount--;
                // Broadcast updated weapon data here...
                return true;
            }
            else
            {
                Debug.LogWarning("No Ammo");
            }
        }
        else
        {
            Debug.LogError("Unable to find selected WeaponType while adding ammo");
        }
        return false;
    }

    GameObject FindRocketTarget()
    {
        // Perform the raycast
        RaycastHit hit;
        if (Physics.Raycast(RocketLauncher.transform.position, Camera.main.transform.forward, out hit, RocketLauncherTrackRange))
        {
            // If the ray hits an object, print its name
            Debug.Log("Hit object: " + hit.collider.name);

            if (!hit.collider.transform.root.gameObject.Equals(m_SpaceShip))
            {
                return hit.collider.gameObject;
            }       
        }

        return null;
    }

    private bool HasAmmo(string id)
    {
        return WeaponSetup.TryGetValue(id, out var data) && data.AmmoCount > 0;
    }

    private bool IsEligibleForRocketLauncherCooldown()
    {
        return currentRocketLauncherFireCount >= MaxLauncherFireCountPerDelay;
    }
}