using UnityEngine;
using Unity.Cinemachine;

public class CinemachineShake : MonoBehaviour
{
    public static CinemachineShake Instance;

    [SerializeField]
    private CinemachineCamera cinemachineCamera;  // Assign via Inspector

    private CinemachineBasicMultiChannelPerlin noiseComp;

    [SerializeField]
    private float resetAmplitude = 0f;

    private float shakeTimer = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (cinemachineCamera == null)
        {
            Debug.LogError("CinemachineCamera not assigned!");
            enabled = false;
            return;
        }

        // Try to get the Noise component directly (assuming it is attached on the same GameObject or child)
        noiseComp = cinemachineCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();

        if (noiseComp == null)
        {
            Debug.LogError("CinemachineBasicMultiChannelPerlin not found on the camera! Add it via Noise extension.");
        }
    }

    public void ShakeCamera(float amplitude, float duration)
    {
        if (noiseComp == null) return;

        noiseComp.AmplitudeGain = amplitude;
        // Optionally adjust frequency: noiseComp.FrequencyGain = something

        shakeTimer = duration;
    }

    private void Update()
    {
        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            if (shakeTimer <= 0f)
            {
                // Reset amplitude
                if (noiseComp != null)
                {
                    noiseComp.AmplitudeGain = resetAmplitude;
                }
            }
        }
    }
}
