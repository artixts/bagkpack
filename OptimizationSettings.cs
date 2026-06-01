using UnityEngine;
 
// Attach to GameManager. Applies performance settings at startup.
public class OptimizationSettings : MonoBehaviour
{
    public int targetFrameRate = 60;
    public int vSyncCount      = 0;
 
    void Awake()
    {
        Application.targetFrameRate     = targetFrameRate;
        QualitySettings.vSyncCount      = vSyncCount;
        QualitySettings.shadowDistance  = 20f;
        QualitySettings.shadowResolution= ShadowResolution.Low;
        QualitySettings.shadowCascades  = 0;
        QualitySettings.pixelLightCount = 2;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
    }
}

