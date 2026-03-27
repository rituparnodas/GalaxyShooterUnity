using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class AIController : Actor
{

    AIKombatComponent AIKombat;
    AiBoss m_bossShip;

    public SpaceShip m_Player;

    [Space(20f)] 
    [SerializeField] float MaxAcceptanceRadius = 50f;
    [SerializeField] float FireDelay = 5f;


    bool bCanFireRocket = true;

    void Start()
    {
        AIKombat = GetComponent<AIKombatComponent>();
        m_bossShip = GetComponent<AiBoss>();
        //m_Player = FindAnyObjectByType<SpaceShip>();

        
    }

    void Update()
    {
        if (m_Player != null)
        {
            //gameObject.transform.LookAt(m_Player.gameObject.transform);
            //Shoot();

            Vector3 IntendDirection = (m_Player.transform.position - gameObject.transform.position).normalized;

            var ShipForward = gameObject.transform.forward;
            var AIForwardIntention = IntendDirection;
            var ForwardThrow = Vector3.Dot(ShipForward, AIForwardIntention);
            var RightThrow = Vector3.Cross(ShipForward, AIForwardIntention).y;
            var UpThrow = Vector3.Cross(ShipForward, AIForwardIntention).x;

            float DirectionModifier = Vector3.Dot(Vector3.up, gameObject.transform.up);

            if (m_bossShip != null)
            {
                //m_bossShip.ForwardInput = ForwardThrow;
                //m_bossShip.PitchInput = UpThrow;
                //m_bossShip.RollInput = RightThrow * DirectionModifier;


            }

            //gameObject.transform.rotation = Quaternion.FromToRotation(gameObject.transform.forward, IntendDirection);

            Shoot();
        }     
    }

    void Shoot()
    {
        if (AIKombat != null && bCanFireRocket)
        {
            AIKombat.ShotMisileOneByOne();
            bCanFireRocket = false;
            StartCoroutine(SetShootPermission(5f));
        }
    }


    IEnumerator SetShootPermission(float Delay)
    {
        yield return new WaitForSeconds(Delay);
        bCanFireRocket = true;
    }
}
