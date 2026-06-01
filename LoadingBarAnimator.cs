using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class LoadingBarAnimator : MonoBehaviour
{
    [Header("Slider Reference")]
    public Slider progressBar;

    [Header("Fill Image")]
    [Tooltip("Drag the Fill image inside the slider here")]
    public Image fillImage;

    [Header("Glow Effect")]
    [Tooltip("Duplicate the fill image and place on top for glow")]
    public Image glowImage;

    [Header("Color Settings")]
    public Color startColor  = new Color(0.8f, 0.2f, 0f);   // dark orange
    public Color middleColor = new Color(1f,   0.5f, 0f);   // bright orange
    public Color endColor    = new Color(1f,   1f,   0.2f); // yellow white

    [Header("Pulse Settings")]
    public float pulseSpeed  = 3f;
    public float pulseAmount = 0.15f;

    [Header("Particle Sparks (optional)")]
    [Tooltip("Assign a particle system for spark effect at bar tip")]
    public ParticleSystem sparkParticles;

    // ════════════════════════════════════════════════════════
    void Start()
    {
        StartCoroutine(AnimateBar());
    }

    // ════════════════════════════════════════════════════════
    void Update()
    {
        if (progressBar == null || fillImage == null) return;

        float progress = progressBar.value;

        // ── Color gradient along progress ───────────────────
        // Start = dark orange, Middle = bright orange, End = yellow
        Color targetColor;
        if (progress < 0.5f)
        {
            targetColor = Color.Lerp(
                startColor, middleColor, progress * 2f);
        }
        else
        {
            targetColor = Color.Lerp(
                middleColor, endColor, (progress - 0.5f) * 2f);
        }
        float pulse = 1f + Mathf.Sin(
            Time.time * pulseSpeed) * pulseAmount;

        fillImage.color = new Color(
            Mathf.Clamp01(targetColor.r * pulse),
            Mathf.Clamp01(targetColor.g * pulse),
            Mathf.Clamp01(targetColor.b * pulse),
            1f
        );

        if (glowImage != null)
        {
            glowImage.color = new Color(
                targetColor.r,
                targetColor.g,
                targetColor.b,
                0.4f + Mathf.Sin(Time.time * pulseSpeed)
                     * 0.2f
            );

          
            glowImage.rectTransform.sizeDelta =
                fillImage.rectTransform.sizeDelta
                + new Vector2(8f, 8f);
        }

       
        if (sparkParticles != null && progress > 0.05f)
        {
            float fillWidth = fillImage.rectTransform
                                       .rect.width * progress;

            Vector3 sparkPos = sparkParticles.transform.localPosition;
            sparkPos.x = fillWidth - (progressBar.GetComponent
                         <RectTransform>().rect.width / 2f);
            sparkParticles.transform.localPosition = sparkPos;
             var emission = sparkParticles.emission;
            emission.rateOverTime = progress * 30f;
        }
    }
 IEnumerator AnimateBar()
    {
    
    if (fillImage != null)
        {
         fillImage.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            fillImage.color = startColor;
        }}}
    
