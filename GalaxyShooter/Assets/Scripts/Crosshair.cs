using UnityEngine;

public class Crosshair : UObject
{
    SpaceShip m_Ship;
    [SerializeField] float Range = 1000f;
    [SerializeField] float HitOffset = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Ship = gameObject.transform.root.GetComponent<SpaceShip>();
    }

    // Update is called once per frame
    void Update()
    {
        if (m_Ship != null)
        {
            Vector3 Start = m_Ship.m_camera.transform.position;

            if (Physics.Raycast(Start, m_Ship.transform.forward, out RaycastHit HitResult, Range))
            {
                gameObject.transform.position = HitResult.point;
            }
        }
    }
}
