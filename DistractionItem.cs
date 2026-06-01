using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DistractionItem : MonoBehaviour
{
    public static Vector3 LastDistractionPosition { get; private set; }
    public static bool DistractionActive { get; private set; }

    private bool _hasImpacted = false;

    void OnCollisionEnter(Collision collision)
    {
        if (_hasImpacted) return;
        _hasImpacted = true;
        LastDistractionPosition = transform.position;
        DistractionActive = true;
        Invoke(nameof(ClearDistraction), 3f);
    }

    void ClearDistraction() => DistractionActive = false;
}