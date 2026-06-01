using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("Inventory Display")]
    public TextMeshProUGUI itemCountText;
    public Slider lightLevelSlider;

    [Header("Enemy Alert")]
    public GameObject alertIcon;
    public TextMeshProUGUI alertText;

    [Header("Interaction")]
    public TextMeshProUGUI interactPrompt;

    [Header("Hints")]
    public TextMeshProUGUI dropHintText;

    
    private InventorySystem _inventory;
    private BackpackLight   _backpackLight;
    private EnemyDetection[] _enemies;

   
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _inventory     = player.GetComponent<InventorySystem>();
            _backpackLight = player.GetComponent<BackpackLight>();
        }

        _enemies = FindObjectsOfType<EnemyDetection>();

      if (alertIcon)    alertIcon.SetActive(false);
        if (interactPrompt) interactPrompt.gameObject.SetActive(false);
        if (dropHintText)   dropHintText.gameObject.SetActive(false);
    }
    void Update()
    {
        UpdateInventoryDisplay();
        UpdateLightBar();
        UpdateAlertDisplay();
    }

    
    void UpdateInventoryDisplay()
    {
        if (_inventory == null || itemCountText == null) return;
        itemCountText.text = 
            $"Backpack: {_inventory.ItemCount} / {_inventory.maxCapacity}";

        if (dropHintText != null)
        {
            dropHintText.gameObject.SetActive(_inventory.ItemCount > 0);
        }
    }

    void UpdateLightBar()
    {
        if (_backpackLight == null || lightLevelSlider == null) return;

        lightLevelSlider.value = Mathf.Lerp(
            lightLevelSlider.value,
            _backpackLight.LightLevel,
            Time.deltaTime * 5f);
        Image fill = lightLevelSlider.fillRect?.GetComponent<Image>();
        if (fill != null)
        {
            fill.color = Color.Lerp(
                new Color(0.2f, 0.8f, 0.2f),   
                new Color(1f, 0.2f, 0f),         
                _backpackLight.LightLevel);
        }
    }

    void UpdateAlertDisplay()
    {
        if (alertIcon == null) return;

        bool anyChasing = false;
        foreach (var e in _enemies)
            if (e.IsChasing) { anyChasing = true; break; }

        alertIcon.SetActive(anyChasing);

        if (alertText != null)
            alertText.gameObject.SetActive(anyChasing);
    }

  
    public void ShowInteractPrompt(string itemName)
    {
        if (interactPrompt == null) return;
        interactPrompt.text = $"[E] Pick up {itemName}";
        interactPrompt.gameObject.SetActive(true);
    }
    public void HideInteractPrompt()
    {
        if (interactPrompt == null) return;
        interactPrompt.gameObject.SetActive(false);
    }
}