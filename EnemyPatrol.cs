using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol")]
    public float patrolRadius = 15f;
    public float waitTime = 2.5f;
    public float patrolSpeed = 2f;

    [Header("Attracted to Light")]
    public bool attractedToLight = true;
    [Range(0f, 1f)]
    public float lightAttractionStrength = 0.3f;

    private NavMeshAgent _agent;
    private Vector3 _startPosition;
    private float _waitTimer;
    private bool _isWaiting;
    private BackpackLight _playerLight;
    private Transform _playerTransform;

    [HideInInspector] public bool IsChasing = false;

    // ════════════════════════════════════════════════════════
    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = patrolSpeed;
        _startPosition = transform.position;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _playerTransform = player.transform;
            _playerLight = player.GetComponent<BackpackLight>();
        }

        // Wait for NavMesh to be ready before starting patrol
        Invoke(nameof(StartPatrol), 0.5f);
    }

    // ════════════════════════════════════════════════════════
    void StartPatrol()
    {
        // Only start if agent is actually on the NavMesh
        if (_agent.isOnNavMesh)
        {
            SetNewPatrolTarget();
        }
        else
        {
            // Keep retrying every 0.5 seconds until on NavMesh
            Invoke(nameof(StartPatrol), 0.5f);
        }
    }

    // ════════════════════════════════════════════════════════
    void Update()
    {
        // Do nothing if chasing or not on NavMesh
        if (IsChasing) return;
        if (!_agent.isOnNavMesh) return;

        if (_isWaiting)
        {
            _waitTimer -= Time.deltaTime;
            if (_waitTimer <= 0f)
            {
                _isWaiting = false;
                SetNewPatrolTarget();
            }
        }
        else
        {
            // Safe check — only call remainingDistance if on NavMesh
            bool arrived = !_agent.pathPending
                        && _agent.remainingDistance < 0.5f;

            if (arrived)
            {
                _isWaiting = true;
                _waitTimer = waitTime;
            }
        }
    }

    // ════════════════════════════════════════════════════════
    private void SetNewPatrolTarget()
    {
        if (!_agent.isOnNavMesh) return;

        Vector3 target = GetRandomNavMeshPoint();

        if (attractedToLight && _playerLight != null
            && _playerLight.LightLevel > 0.3f)
        {
            float blend = _playerLight.LightLevel * lightAttractionStrength;
            target = Vector3.Lerp(target, _playerTransform.position, blend);

            if (!IsOnNavMesh(target, out Vector3 adjusted))
                target = GetRandomNavMeshPoint();
            else
                target = adjusted;
        }

        _agent.SetDestination(target);
    }

    // ════════════════════════════════════════════════════════
    private Vector3 GetRandomNavMeshPoint()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 dir = Random.insideUnitSphere * patrolRadius;
            dir.y = 0;
            Vector3 candidate = _startPosition + dir;

            if (IsOnNavMesh(candidate, out Vector3 result))
                return result;
        }

        // Fallback — return current position if no point found
        return transform.position;
    }

    // ════════════════════════════════════════════════════════
    private bool IsOnNavMesh(Vector3 point, out Vector3 result)
    {
        if (NavMesh.SamplePosition(point, out NavMeshHit hit, 2f,
            NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }
        result = Vector3.zero;
        return false;
    }

    // ════════════════════════════════════════════════════════
#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(
            Application.isPlaying ? _startPosition : transform.position,
            patrolRadius);
    }
#endif
}