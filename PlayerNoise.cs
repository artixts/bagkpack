using UnityEngine;
 
// Attach to PlayerRoot alongside PlayerController.
public class PlayerNoise : MonoBehaviour
{
    [Header("Noise Levels (0 = silent, 1 = very loud)")]
    [Range(0f, 1f)] public float standingNoise  = 0.05f;
    [Range(0f, 1f)] public float walkingNoise   = 0.3f;
    [Range(0f, 1f)] public float sprintingNoise = 0.9f;
    [Range(0f, 1f)] public float crouchingNoise = 0.1f;
 
    [Tooltip("Radius enemies can hear the player")]
    public float hearingRadius = 12f;
 
    private PlayerController _player;
    public float CurrentNoise { get; private set; }
 
    void Awake() => _player = GetComponent<PlayerController>();
 
    void Update()
    {
        float speed = GetComponent<CharacterController>().velocity.magnitude;
 
        if (speed < 0.1f)        CurrentNoise = standingNoise;
        else if (_player.IsCrouching) CurrentNoise = crouchingNoise;
        else if (_player.IsSprinting) CurrentNoise = sprintingNoise;
        else                      CurrentNoise = walkingNoise;
    }
 
    // Enemy calls this to get the effective hearing radius this frame
    public float GetHearingRadius() => hearingRadius * CurrentNoise;
}
 
