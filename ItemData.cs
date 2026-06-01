
using UnityEngine;
 

[CreateAssetMenu(fileName = "NewItem",
    menuName = "ShadowBackpack/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Identity")]
    public string itemName = "Unknown Item";
    [TextArea]
    public string description = "A mysterious object.";
 
    [Header("Gameplay Values")]
    [Range(0f, 2f)] public float glowContribution = 1f;
    public bool canBeThrown = true;
 
    [Header("Visuals")]
    public GameObject worldPrefab;
    public Sprite uiIcon;
}
