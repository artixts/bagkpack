using UnityEngine;
   public class AudioSystem : MonoBehaviour
{
 public static AudioSystem Instance { get; private set; }
 
    [Header("Audio Sources")]
     public AudioSource ambientSource;
     public AudioSource footstepSource;
     public AudioSource sfxSource;
 
     [Header("Footstep Clips")]
    public AudioClip[] walkFootsteps;
    public AudioClip[] sprintFootsteps;
    public AudioClip[] crouchFootsteps;
 
    [Header("Footstep Timing")]
    public float walkStepInterval   = 0.5f;
    public float sprintStepInterval = 0.3f;
    public float crouchStepInterval = 0.7f;
 
    [Header("Ambient")]
    public AudioClip ambientLoop;
 
    private PlayerController _player;
    private float _stepTimer;
 
    void Awake()
    {
     if (Instance != null && Instance != this)
        { Destroy(gameObject); return; }
             Instance = this;
    }
 
    void Start()
    {
    GameObject p = GameObject.FindGameObjectWithTag("Player");
     if (p) _player = p.GetComponent<PlayerController>();
         if (ambientSource && ambientLoop){
            ambientSource.clip   = ambientLoop;
            ambientSource.loop   = true;
            ambientSource.volume = 0.4f;
            ambientSource.Play();
        }
    }
 
    void Update() => HandleFootsteps();
 
    void HandleFootsteps() {
        if (_player == null) return;
        CharacterController cc = _player.GetComponent<CharacterController>();
        if (cc == null || cc.velocity.magnitude < 0.2f) return;
 
        float interval; AudioClip[] clips;
        if (_player.IsSprinting)
        { interval = sprintStepInterval; clips = sprintFootsteps; }
        else if (_player.IsCrouching)
        { interval = crouchStepInterval; clips = crouchFootsteps; }
        else
        { interval = walkStepInterval;   clips = walkFootsteps; }
 
        _stepTimer -= Time.deltaTime;
        if (_stepTimer <= 0f && clips != null && clips.Length > 0) {
            _stepTimer = interval;
            footstepSource.PlayOneShot(
                clips[Random.Range(0, clips.Length)],
                _player.IsSprinting ? 0.8f : 0.4f);
        }
    }
 
    public void PlaySFX(AudioClip clip, Vector3 pos, float vol = 1f)  {
        if (clip) AudioSource.PlayClipAtPoint(clip, pos, vol);
    }
}
