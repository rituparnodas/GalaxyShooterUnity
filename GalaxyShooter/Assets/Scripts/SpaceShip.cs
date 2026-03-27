using System.ComponentModel;
using System.Drawing;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// TODO Refactor
public class SpaceShip : Actor
{
    public float Acceleration = 0.5f;
    public float ThrustAcceleration = 0.5f;
    public float TurnSpeed = 1f;
    public float TurnSpeed_SecondRoot_Yaw = 1f;
    public float TurnSpeed_SecondRoot_Pitch = 1f;

    public float MaxRoll_Mesh = 30f;
    public float MaxPitch_Mesh = 30f;

    public float DefaultFOV = 90f;
    public float ThrustFOV = 111f;

    [Space(5)]
    [SerializeField] float FOVLerpSpeed = 1f;
    [SerializeField] float FOVResetSpeed = 1f;

    [Space(5)]
    [SerializeField] GameObject SpaceShipMesh = null;
    [SerializeField] GameObject YawRoot = null;
    public RectTransform UIObject;
    public Camera m_camera = null;
    public bool bIsAI = false;

    [Space(15)]
    [SerializeField] MeshRenderer[] NitroMeshs;
    [SerializeField] float DefaultNitroIntensity = 1f;
    [SerializeField] float MinNitroIntensity = 2f;
    [SerializeField] float MaxNitroIntensity = 10f;
    [SerializeField] float NitroLerpSpeed = 1f;
    [SerializeField] float NitroDecaySpeed = 1f;
    [SerializeField] Vector2 ScrollingSpeed = new Vector2(1f, 1f);
    float CurrentNitroIntensity;
    float NitroAlpha = 0f;
    [SerializeField] UnityEngine.Color DefaultNitroEmmisiveColor;

    float CurrentAcceleration;
    Rigidbody rb = null;
    Vector3 Velocity;
    float RotateAxis_Up;
    float RotateAxis_Right;

    float Mesh_Roll;
    float Mesh_Pitch;
    float Mesh_Roll_SecondRoot;
    float Mesh_Pitch_SecondRoot;
    float AccelInput = 0f;
    private KombatComponent m_KombatComponent;
    private HealthComponent m_HealthComponent;
    private CameraShake m_CameraShake;

    public KombatComponent KombatComponent
    {
        get
        {
            return m_KombatComponent;
        }

        set
        {
            m_KombatComponent = value;
        }
    }

    public virtual void Start()
    {
        if (!bIsAI) m_camera = Camera.main;

        rb = gameObject.GetComponent<Rigidbody>();
        KombatComponent = gameObject.GetComponent<KombatComponent>();

        CurrentAcceleration = Acceleration;

        m_HealthComponent = gameObject.GetComponent<HealthComponent>();
        if (m_HealthComponent != null)
        {
            m_HealthComponent.OnGettingHit.AddListener(OnGettingDamage);
        }

        m_CameraShake = gameObject.GetComponent<CameraShake>();

        CurrentNitroIntensity = DefaultNitroIntensity;
    }

    public virtual void Update()
    {
        // Total Rotation In WorldSpace
        transform.Rotate(Vector3.up, RotateAxis_Up, Space.Self);
        transform.Rotate(Vector3.right, -RotateAxis_Right, Space.Self);

        // Mesh Rotation In LocalSpace
        if (SpaceShipMesh != null)
        {
            Vector3 Rotation = SpaceShipMesh.transform.localEulerAngles;
            Rotation.x = Mesh_Pitch;
            Rotation.z = -Mesh_Roll;
            SpaceShipMesh.transform.localEulerAngles = Rotation;
        }
        if (YawRoot != null)
        {
            Vector3 Rotation = YawRoot.transform.localEulerAngles;
            Rotation.z = -Mesh_Roll_SecondRoot;
            Rotation.x = -Mesh_Pitch_SecondRoot;
            YawRoot.transform.localEulerAngles = Rotation;
        }

        if (bIsAI)
        {
            Debug.Log("Base");
        }

        UpdateNitroControl(CurrentNitroIntensity);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.collider.gameObject.name);
    }

    private void OnGettingDamage(float Health)
    {
        if (m_CameraShake != null)
        {
            Debug.Log("OnGettingDamage");
            m_CameraShake.SetShake();
        }
    }

    public void ThrustInput(float Val)
    {
        CurrentAcceleration = Val > 0f ? Mathf.Lerp(CurrentAcceleration, ThrustAcceleration, Time.deltaTime) : Mathf.Lerp(CurrentAcceleration, Acceleration, Time.deltaTime);

        if (Val > 0f && AccelInput > 0.0f)
        {
            m_camera.fieldOfView = Mathf.Lerp(m_camera.fieldOfView, ThrustFOV, Time.deltaTime * FOVLerpSpeed);

            CurrentNitroIntensity = Mathf.Lerp(CurrentNitroIntensity, MaxNitroIntensity, Time.deltaTime * NitroLerpSpeed);
            NitroAlpha = Mathf.Clamp(CurrentNitroIntensity / MaxNitroIntensity, 0.001f, 1f);
        }
        else if (Val == 0f)
        {
            m_camera.fieldOfView = Mathf.Lerp(m_camera.fieldOfView, DefaultFOV, Time.deltaTime * FOVResetSpeed);

            CurrentNitroIntensity = Mathf.Lerp(CurrentNitroIntensity, MinNitroIntensity, Time.deltaTime * NitroDecaySpeed);
            NitroAlpha = Mathf.Clamp(1 - (MinNitroIntensity / CurrentNitroIntensity), 0.001f, 1f);
        }      
    }

    public void MoveForward(float Val)
    {
        AccelInput = Val;

        Vector3 Force = gameObject.transform.forward * CurrentAcceleration * Val;

        if (rb != null)
        {
            rb.AddForce(Force, ForceMode.Force);

            Mesh_Pitch = Mathf.Lerp(Mesh_Pitch, Mathf.Clamp(Val, -1f, 1f) * MaxPitch_Mesh, Time.deltaTime);
        }

        //if (Val > 0f) 
        //{
        //    CurrentNitroIntensity = Mathf.Lerp(DefaultNitroIntensity, MinNitroIntensity, Time.deltaTime * NitroLerpSpeed);
        //}
        //else if (Val == 0f)
        //{
        //    CurrentNitroIntensity = Mathf.Lerp(CurrentNitroIntensity, DefaultNitroIntensity, Time.deltaTime * NitroLerpSpeed);
        //}

    }

    public void MoveSide(float Val)
    {
        Vector3 Force = gameObject.transform.right * Acceleration * Val;

        if (rb != null)
        {
            rb.AddForce(Force, ForceMode.Force);

            Mesh_Roll = Mathf.Lerp(Mesh_Roll, Mathf.Clamp(Val, -1f, 1f) * MaxRoll_Mesh, Time.deltaTime);
        }
    }

    public void MoveUpInput(float Val)
    {
        RotateAxis_Up = Mathf.Lerp(RotateAxis_Up, Val * TurnSpeed, Time.deltaTime);

        Mesh_Roll_SecondRoot = Mathf.Lerp(Mesh_Roll_SecondRoot, Val * TurnSpeed_SecondRoot_Yaw, Time.deltaTime);
    }

    public void MoveRightInput(float Val)
    {
        RotateAxis_Right = Mathf.Lerp(RotateAxis_Right, Val * TurnSpeed, Time.deltaTime);

        Mesh_Pitch_SecondRoot = Mathf.Lerp(Mesh_Pitch_SecondRoot, Val * TurnSpeed_SecondRoot_Pitch, Time.deltaTime);
    }

    void UpdateNitroControl(float Val)
    {
        for (int i = 0; i < NitroMeshs.Length; i++)
        {
            MeshRenderer meshRenderer = NitroMeshs[i];
            if (meshRenderer != null)
            {
                // Glow
                Material material = meshRenderer.material;
                material.SetColor("_EmissionColor", DefaultNitroEmmisiveColor * Val);

                // Adjust the color's alpha value
                UnityEngine.Color BaseColor = material.GetColor("_Color");
                BaseColor.a = NitroAlpha; 
                material.SetColor("_BaseColor", BaseColor);

                //Panner or UV Scrolling Effect
                if (material.GetTexture("_MetallicGlossMap"))
                {
                    //Vector2 textureOffset = material.GetTextureOffset("_MetallicGlossMap");
                    //textureOffset += ScrollingSpeed * Time.deltaTime;
                    //material.SetTextureOffset("_MetallicGlossMap", textureOffset);
                    //Debug.Log("_MetallicGlossMap Found");
                }
                else
                {
                    //Debug.Log("_MetallicGlossMap Not Found");
                }

               


                meshRenderer.material = material;
                //DynamicGI.UpdateEnvironment();
            }
        }
    }
}
