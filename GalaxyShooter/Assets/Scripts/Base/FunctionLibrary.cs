using UnityEngine;

public enum ECommands
{
    EC_NONE,

    EC_DAMAGE,
    EC_DEAD,
    EC_THREAT
}

public class FunctionLibrary
{

    public static void ApplyDamage(float Damage, Collider other)
    {
        Subject.Instance?.Notify(ECommands.EC_DAMAGE, Damage, other.gameObject.transform.root.gameObject);
    }

    public static GameObject SpawnEmitterAtLocation(ParticleSystem Template, Vector3 Location, Quaternion rotation, float Scale = 1f)
    {
        GameObject particle = GameObject.Instantiate(Template.gameObject, Location, rotation);
        if (particle != null)
        {
            particle.transform.localScale = Scale * Vector3.one;
        }
        return particle;
    }

}