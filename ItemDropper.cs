using UnityEngine;
 
// Attach to PlayerRoot. Handles dropping (Q) and throwing items.
public class ItemDropper : MonoBehaviour
{
    public float dropDistance = 1.5f;
    public float throwForce   = 12f;
 
    private InventorySystem _inventory;
    private PlayerInputActions _input;
    private Camera _camera;
 
    void Awake()
    {
        _inventory = GetComponent<InventorySystem>();
        _input = new PlayerInputActions();
        _input.Player.Enable();
        _camera = Camera.main;
    }
 
    void Update()
    {
        if (_input.Player.Drop.WasPressedThisFrame()) DropItem();
    }
 
    public void DropItem()
    {
        ItemData dropped = _inventory.DropLastItem();
        if (dropped == null || dropped.worldPrefab == null) return;
        Vector3 pos = transform.position
                    + transform.forward * dropDistance
                    + Vector3.up * 0.3f;
        Instantiate(dropped.worldPrefab, pos, Quaternion.identity);
    }
 
    public void ThrowItem()
    {
        ItemData thrown = _inventory.DropLastItem();
        if (thrown == null || thrown.worldPrefab == null) return;
        Vector3 pos = _camera.transform.position
                    + _camera.transform.forward;
        GameObject obj = Instantiate(thrown.worldPrefab, pos,
                                     Quaternion.identity);
        Rigidbody rb = obj.GetComponent<Rigidbody>()
                    ?? obj.AddComponent<Rigidbody>();
        rb.AddForce(_camera.transform.forward * throwForce,
                    ForceMode.Impulse);
    }
 
    void OnDestroy() => _input?.Player.Disable();
}
