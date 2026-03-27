using UnityEngine;

// TODO Refactor
public class BulletBase : Actor
{
    public SpaceShip Owner = null;
    Rigidbody rb = null;

    [SerializeField] float ForceAmount = 2f;
    [SerializeField] float LifeSpanTime = 4f;
    [SerializeField] float Damage = 1f;
    [SerializeField] ParticleSystem Particle = null;

    bool bCanDestroy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.AddForce(gameObject.transform.forward * ForceAmount, ForceMode.Impulse);

        Invoke("SetCanDestroy", 0.1f);
        Invoke("LifeSpan", LifeSpanTime);
    }

    void SetCanDestroy()
    {
        bCanDestroy = true;

       
    }

    public void AddVelocityOffset(Vector3 Offset)
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        Vector3 Vel = rb.linearVelocity;
        float Magnitute = Vel.magnitude;
        Vector3 Dir = Vel.normalized;

        Vector3 NewVelocity = (Dir * Magnitute) + Offset;

        rb.linearVelocity = NewVelocity;
    }

    void LifeSpan()
    {
        Destroy(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (bCanDestroy)
        {
            //gameObject.transform.rotation = Quaternion.LookRotation(rb.linearVelocity.normalized);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (bCanDestroy)
        {
            FunctionLibrary.ApplyDamage(Damage, other);
            GameObject particle = FunctionLibrary.SpawnEmitterAtLocation(Particle, transform.position, Quaternion.identity, Random.Range(10f, 13f));
            if (particle != null) Destroy(particle, 3f);

            Destroy(this.gameObject, 0.03f);
        }
    }
}