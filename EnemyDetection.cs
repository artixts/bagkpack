using UnityEngine;
using UnityEngine.AI;
 
public class EnemyDetection : MonoBehaviour
{
    public enum EnemyState
        { Patrolling, Alerted, Chasing, Searching, Returning }
 
    [Header("Vision")]
    public float visionRange = 12f;
    public float visionAngle = 55f;   // half-angle (120 deg total)
    public Transform eyeTransform;
 
    [Header("Detection Thresholds")]
    public float alertThreshold = 0.3f;
    public float chaseThreshold = 0.8f;
    public float detectionDecayRate = 0.4f;
 
    [Header("Chase")]
    public float chaseSpeed     = 5f;
    public float searchDuration = 6f;
 
    [Header("Eye Lights")]
    public Light[] eyeLights;
    public Color patrolColor = new Color(0.8f, 0.1f, 0f);
    public Color alertColor  = new Color(1f,   0.6f, 0f);
    public Color chaseColor  = new Color(1f,   0f,   0f);
 
    private NavMeshAgent _agent;
    private EnemyPatrol  _patrol;
    private Transform    _playerTransform;
    private BackpackLight _playerLight;
    private PlayerNoise   _playerNoise;
    private float   _detectionScore;
    private Vector3 _lastKnownPosition;
    private float   _searchTimer;
 
    public EnemyState CurrentState { get; private set; }
    public bool IsChasing => CurrentState == EnemyState.Chasing;
     void update(){
        Debug.Log($"Detection Score: {_detectionScore} | State: {CurrentState}");
        if(_playerTransform == null)return;

 }
    void Start()
    {
        _agent  = GetComponent<NavMeshAgent>();
        _patrol = GetComponent<EnemyPatrol>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _playerTransform = player.transform;
            _playerLight     = player.GetComponent<BackpackLight>();
            _playerNoise     = player.GetComponent<PlayerNoise>();
        }
    }
 
    void Update()
    {
        if (_playerTransform == null) return;
        UpdateDetection();
        UpdateStateMachine();
        UpdateEyeColor();
    }
 
    void UpdateDetection()
    {
        float detect = Mathf.Max(CheckVision(), CheckHearing());
 
        if (DistractionItem.DistractionActive)
        {
            float d = Vector3.Distance(transform.position,
                DistractionItem.LastDistractionPosition);
            if (d < 15f)
            {
                _lastKnownPosition = DistractionItem.LastDistractionPosition;
                if (CurrentState == EnemyState.Patrolling)
                    SetState(EnemyState.Searching);
            }
        }
 
        if (detect > 0f)
        {
            _detectionScore = Mathf.MoveTowards(
                _detectionScore, 1f, detect * Time.deltaTime);
            _lastKnownPosition = _playerTransform.position;
        }
        else
        {
            _detectionScore = Mathf.MoveTowards(
                _detectionScore, 0f, detectionDecayRate * Time.deltaTime);
        }
    }
 
    float CheckVision()
    {
        Vector3 toPlayer = _playerTransform.position - eyeTransform.position;
        float dist = toPlayer.magnitude;
        if (dist > visionRange) return 0f;
        if (Vector3.Angle(eyeTransform.forward, toPlayer) > visionAngle)
            return 0f;
        if (Physics.Raycast(eyeTransform.position, toPlayer.normalized,
            out RaycastHit hit, visionRange))
            if (!hit.collider.CompareTag("Player")) return 0f;
 
        float distFactor = 1f - (dist / visionRange);
        float lightBonus = _playerLight != null
                         ? _playerLight.LightLevel : 0.5f;
        return Mathf.Clamp01(distFactor * (0.5f + lightBonus * 0.8f) * 2f);
    }
 
    float CheckHearing()
    {
        if (_playerNoise == null) return 0f;
        float hearRadius = _playerNoise.GetHearingRadius();
        float dist = Vector3.Distance(transform.position,
                                      _playerTransform.position);
        if (dist > hearRadius) return 0f;
        return (1f - dist / hearRadius) * _playerNoise.CurrentNoise;
    }
 
    void UpdateStateMachine()
    {
        switch (CurrentState)
        {
            case EnemyState.Patrolling:
                _patrol.IsChasing = false;
                if (_detectionScore >= chaseThreshold)
                    SetState(EnemyState.Chasing);
                else if (_detectionScore >= alertThreshold)
                    SetState(EnemyState.Alerted);
                break;
            case EnemyState.Alerted:
                _agent.SetDestination(_lastKnownPosition);
                _agent.speed = _patrol.patrolSpeed * 1.3f;
                if (_detectionScore >= chaseThreshold)
                    SetState(EnemyState.Chasing);
                else if (_detectionScore < alertThreshold * 0.5f)
                    SetState(EnemyState.Patrolling);
                break;
            case EnemyState.Chasing:
                _patrol.IsChasing = true;
                _agent.speed = chaseSpeed;
                _agent.SetDestination(_playerTransform.position);
                if (_detectionScore <= 0f) SetState(EnemyState.Searching);
                break;
            case EnemyState.Searching:
                _patrol.IsChasing = true;
                _agent.SetDestination(_lastKnownPosition);
                _searchTimer -= Time.deltaTime;
                if (_detectionScore >= chaseThreshold)
                    SetState(EnemyState.Chasing);
                if (_searchTimer <= 0f || _agent.remainingDistance < 0.5f)
                    SetState(EnemyState.Returning);
                break;
            case EnemyState.Returning:
                _patrol.IsChasing = false;
                SetState(EnemyState.Patrolling);
                break;
        }
    }
 
    void SetState(EnemyState s)
    {
        CurrentState = s;
        if (s == EnemyState.Searching) _searchTimer = searchDuration;
    }
 
    void UpdateEyeColor()
    {
        Color c = CurrentState switch {
            EnemyState.Chasing   => chaseColor,
            EnemyState.Alerted   => alertColor,
            EnemyState.Searching => alertColor,
            _                    => patrolColor
        };
        foreach (var l in eyeLights)
            if (l) l.color = Color.Lerp(l.color, c, Time.deltaTime * 5f);
    }
}
