using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine; // Correct, new namespace
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private CinemachineCamera cmCamera;

    // We will cache the noise component here for efficiency
    private CinemachineBasicMultiChannelPerlin perlinNoise;

    private float shakerTimer;
    private float shakerTimerTotal;
    private float startingIntensity;

    void Awake()
    {
        Instance = this;
        cmCamera = GetComponent<CinemachineCamera>();

        // Get the Noise component from the pipeline and cast it
        var noise = cmCamera.GetCinemachineComponent(CinemachineCore.Stage.Noise);
        perlinNoise = noise as CinemachineBasicMultiChannelPerlin;
    }

    public void ShakeCamera(float intensity, float time)
    {
        // Safety check in case the camera doesn't have a Noise profile
        if (perlinNoise != null)
        {
            // Use the new property 'AmplitudeGain'
            perlinNoise.AmplitudeGain = intensity;

            startingIntensity = intensity;
            shakerTimerTotal = time;
            shakerTimer = time;
        }
    }

    private void Update()
    {
        if (shakerTimer > 0)
        {
            shakerTimer -= Time.deltaTime;

            if (perlinNoise != null)
            {
                // Linearly decrease the intensity over time
                // Use the new property 'AmplitudeGain'
                perlinNoise.AmplitudeGain = Mathf.Lerp(startingIntensity, 0f, 1f - (shakerTimer / shakerTimerTotal));
            }
        }
    }
}