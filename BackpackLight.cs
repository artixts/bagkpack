using UnityEngine;

public class BackpackLight : MonoBehaviour
{
    [Header("Light Reference")]
    public Light backpackPointLight;
 
    [Header("Light Curve")]
    public float minIntensity = 0.3f;
    public float maxIntensity = 4.5f;
    public int   maxItems = 10;
    public float transitionSpeed = 3f;
 
    [Header("Light Range")]
    public float minRange = 4f;
    public float maxRange = 15f;
 
    [Header("Detection")]
    public float maxDetectionRange = 20f;
    public float minDetectionRange = 3f;
 
    private int   _currentItemCount = 0;
    private float _targetIntensity;
    private float _targetRange;

    public float LightLevel    { get; private set; }
    public float DetectionRange{ get; private set; }
 
    void Start() {
        if (backpackPointLight == null)
            backpackPointLight = GetComponentInChildren<Light>();
        UpdateLightTargets();
    }
 
    void Update(){
        backpackPointLight.intensity = Mathf.Lerp(
            backpackPointLight.intensity, _targetIntensity,
            Time.deltaTime * transitionSpeed);
        backpackPointLight.range = Mathf.Lerp(
            backpackPointLight.range, _targetRange,
            Time.deltaTime * transitionSpeed);
    }
 
    
    public void SetItemCount(int count) {
        _currentItemCount = Mathf.Clamp(count, 0, maxItems);
        UpdateLightTargets(); }
 
    private void UpdateLightTargets() {
        
        LightLevel = Mathf.InverseLerp(0, maxItems, _currentItemCount);
        _targetIntensity = Mathf.Lerp(minIntensity, maxIntensity, LightLevel);
        _targetRange     = Mathf.Lerp(minRange,     maxRange,     LightLevel);
        DetectionRange   = Mathf.Lerp(minDetectionRange,
                                       maxDetectionRange, LightLevel);
    }
 
    public int GetItemCount() => _currentItemCount;
}
