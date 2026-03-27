using Unity.VisualScripting;
using UnityEngine;

public class Astroid : UObject, IObserver
{
    HealthComponent hc;

    public float MaxSizeRange = 50f;

    bool bIsDestroyed;

    [SerializeField] ParticleSystem ExplosionSmoke;

    void Start()
    {
        Subject.Instance?.AddObsever(this);

        hc = GetComponent<HealthComponent>();

        gameObject.transform.localScale = Vector3.one * Random.Range(4f, MaxSizeRange);

        if (gameObject.transform.parent != null)
        {
            gameObject.transform.parent = null;
        }
        
        InvokeRepeating(nameof(SetRandomVelocity), 0.01f, 15f);
    }

    void Update()
    {

    }

    private void OnDestroy()
    {
        Subject.Instance?.RemoveObsever(this);
    }

    void SetRandomVelocity()
    {
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.angularVelocity = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-1f, 1f), Random.Range(-0.5f, 0.5f));
            rb.linearVelocity = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f));
        }
    }

    public void OnNotify(params object[] param)
    {
        if (bIsDestroyed) return;

        ECommands cmd = (ECommands)param[0];
        if (cmd.Equals(ECommands.EC_DEAD))
        {
            GameObject go = (GameObject)param[1];

            if (go != null && go.Equals(gameObject))
            {
                Vector3 size = gameObject.transform.localScale;

                if (size.magnitude <= 7f)
                {
                    GameObject particle = FunctionLibrary.SpawnEmitterAtLocation(ExplosionSmoke, gameObject.transform.localPosition, Quaternion.identity, size.magnitude);
                    if (particle != null)
                    {
                        Destroy(particle, 5f);
                    }

                    bIsDestroyed = true;
                    Destroy(gameObject);
                }
                else
                {
                    GameObject particle = FunctionLibrary.SpawnEmitterAtLocation(ExplosionSmoke, gameObject.transform.localPosition, Quaternion.identity, size.magnitude);
                    if (particle != null)
                    {
                        Destroy(particle, 5f);
                    }

                    gameObject.transform.localScale = size / 2;
                    hc.Reset();
                }
            }
        }
    }
}
