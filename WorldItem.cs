using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WorldItem : MonoBehaviour
{
    public ItemData itemData;
    public float pickupRadius = 2.5f;

    private bool _canPickup = false;
    private PlayerInputActions _input;
    private InventorySystem _inventory;
    private GameUI _gameUI;

    // ════════════════════════════════════════════════════════
    void Start()
    {
        _input = new PlayerInputActions();
        _input.Player.Enable();
        _inventory = FindObjectOfType<InventorySystem>();

        // Find the GameUI in the scene
        _gameUI = FindObjectOfType<GameUI>();

        GetComponent<Collider>().isTrigger = true;
    }

    // ════════════════════════════════════════════════════════
    void Update()
    {
        if (_canPickup && _input.Player.Interact.WasPressedThisFrame())
            TryPickup();
    }

    // ════════════════════════════════════════════════════════
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _canPickup = true;

            // Show the interact prompt with item name
            if (_gameUI != null && itemData != null)
                _gameUI.ShowInteractPrompt(itemData.itemName);
        }
    }

    // ════════════════════════════════════════════════════════
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _canPickup = false;

            // Hide the prompt when player walks away
            if (_gameUI != null)
                _gameUI.HideInteractPrompt();
        }
    }

    // ════════════════════════════════════════════════════════
    void TryPickup()
    {
        if (_inventory == null || itemData == null) return;

        bool added = _inventory.TryAddItem(itemData);
        if (added)
        {
            // Hide prompt before destroying
            if (_gameUI != null)
                _gameUI.HideInteractPrompt();

            Destroy(gameObject);
        }
        else
        {
            // Show full message
            if (_gameUI != null)
                _gameUI.ShowInteractPrompt("Backpack Full!");
        }
    }

    // ════════════════════════════════════════════════════════
    void OnDestroy()
    {
        _input?.Player.Disable();
    }
}