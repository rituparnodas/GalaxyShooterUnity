using System.ComponentModel;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputComponent : Component
{
    private Vector2 m_Look;
    private Vector2 m_Move;
    private float m_Sprint;


    SpaceShip m_SpaceShip = null;

    void Start()
    {

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        Invoke("Init", 0.5f);
        
    }

    void Update()
    {
        //Debug.Log("Look : " + m_Look);

        if (m_SpaceShip != null)
        {
            m_SpaceShip.MoveForward(m_Move.y);
            m_SpaceShip.MoveSide(m_Move.x);

            m_SpaceShip.MoveRightInput(m_Look.y);
            m_SpaceShip.MoveUpInput(m_Look.x);

            m_SpaceShip.ThrustInput(m_Sprint);
        }
    }

    void Init()
    {
        m_SpaceShip = GetComponent<SpaceShip>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        m_Move = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        m_Look = context.ReadValue<Vector2>();
    }
    public void OnSprint(InputAction.CallbackContext context)
    {
        m_Sprint = context.ReadValue<float>();
    }

    public void Attack(InputAction.CallbackContext context)
    {      
        if (m_SpaceShip != null)
        {
            if (context.performed && context.ReadValueAsButton())
            {
                m_SpaceShip.KombatComponent.Fire("Rifle");
            }

            if (context.canceled)
            {
                m_SpaceShip.KombatComponent.StopFire("Rifle");
            }
        }
    }

    public void AltAttack(InputAction.CallbackContext context)
    {
        if (context.performed && context.ReadValueAsButton())
        {
            if (m_SpaceShip != null && m_SpaceShip.KombatComponent != null)
            m_SpaceShip.KombatComponent.Fire("Projectile");
        }
    }
}