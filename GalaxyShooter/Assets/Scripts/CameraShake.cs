using System.Collections;
using UnityEngine;

public class CameraShake : UObject
{
    public GameObject camTransform; // The camera to shake
    public float DefaultShakeDuration = 0.5f;
    float shakeDuration = 0f; // Duration of the shake
    public float shakeAmount = 0.7f; // Amplitude of the shake
    public float decreaseFactor = 1.0f; // How quickly the shake decreases
    public float ShakeCooldown = 1.0f;

    Vector3 originalPos; // Original position of the camera
    bool bIsCooldown;


    void Awake()
    {
        
    }

    void OnEnable()
    {
        originalPos = camTransform.transform.localPosition;
    }

    public void SetShake()
    {
        if (!bIsCooldown)
        {
            bIsCooldown = true;
            shakeDuration = DefaultShakeDuration;
            StartCoroutine(ResetCooldown());
        }      
    }

    void Update()
    {
        if (shakeDuration > 0)
        {
            camTransform.transform.localPosition = originalPos + Random.insideUnitSphere * shakeAmount;
            shakeDuration -= Time.deltaTime * decreaseFactor;
        }
        else
        {
            shakeDuration = 0f;
            camTransform.transform.localPosition = originalPos;
        }
    }

    IEnumerator ResetCooldown()
    {
        yield return new WaitForSeconds(ShakeCooldown);
        bIsCooldown = false;
    }
}
