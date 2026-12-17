using UnityEngine;

public class PlaneCrosshair : MonoBehaviour
{
    [SerializeField]
    RectTransform _crosshair;
    [SerializeField]
    RectTransform _lockMarker;
    [SerializeField] 
    RectTransform _leadIndicator;
    [SerializeField]
    Transform _gunMuzzle;
    [SerializeField]
    float _aimDist = 800f;

    [Header("Aim Lock Settings")]
    [SerializeField]
    LayerMask _obstructionMask;
    [SerializeField]
    float _lockAngle = 40f;
    [SerializeField]
    float _timeToLock = .25f;
    [SerializeField]
    float _lockSizeMultiplier = 2f;
    Vector2 _lockBaseSize;
    float _lockProgress;
    float _lockRange => _aimDist - 200f;
    float _distWeight = .005f;
    Transform _candidate;

    public Transform LockedTarget { get; private set; }
    private void Awake()
    {
        _lockBaseSize = _lockMarker.sizeDelta;    
    }

    public void UpdateCrosshair(Camera cam)
    {
        UpdateUI(cam);
        UpdateLock();
    }

    public void AdjustCrosshair()
    {
        Vector3 aimPoint = _gunMuzzle.position + _gunMuzzle.forward * _aimDist;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(aimPoint);
        _crosshair.position = screenPos;
    }
    void UpdateUI(Camera cam)
    {
        AdjustCrosshair();

        if (_candidate != null)
        {
            _lockMarker.gameObject.SetActive(true);
            SetUIPosition(cam, _lockMarker, _candidate.position);
        }
        else
            _lockMarker.gameObject.SetActive(false);
    }
    void SetUIPosition(Camera cam, RectTransform ui, Vector3 worldPos)
    {
        Vector3 screenspace = cam.WorldToScreenPoint(worldPos);
        bool inFront = screenspace.z > 0f;
        ui.gameObject.SetActive(inFront);
        if (inFront)
            ui.position = screenspace;
    }
    public void UpdateLock()
    {
        Transform best = FindBestTarget();

        if (best != _candidate)
        {
            _candidate = best;
            _lockProgress = 0f;
            LockedTarget = null;
        }

        if (_candidate == null)
            return;
        if (_timeToLock <= 0)
            LockedTarget = _candidate;

        _lockProgress += Time.deltaTime;
        AnimateLockIn(_lockMarker, _lockSizeMultiplier);

        if (_lockProgress >= _timeToLock)
        {
            LockedTarget = _candidate;
        }
    }
    Transform FindBestTarget()
    {
        Transform bestTarget = null;
        float bestScore = float.MaxValue;
        float sqrRange = _lockRange * _lockRange;

        foreach (var enemy in Enemy.Active)
        {
            Vector3 toTarget = enemy.transform.position - _gunMuzzle.position;
            float sqrDist = toTarget.sqrMagnitude;
            if (sqrDist > sqrRange)
                continue;

            float angle = Vector3.Angle(_gunMuzzle.forward, toTarget);
            if (angle > _lockAngle)
                continue;

            float dist = Mathf.Sqrt(sqrDist);


            //line of sight check
            if (Physics.Raycast(_gunMuzzle.position, toTarget / dist, dist, _obstructionMask))
                continue;

            float score = angle + dist * _distWeight;
            if(score< bestScore)
            {
                bestScore = score;
                bestTarget = enemy.transform;
            }
        }

        return bestTarget;
    }

    void AnimateLockIn(RectTransform ui, float sizeMultiplier)
    {
        
        float t = Mathf.Clamp01(_lockProgress / _timeToLock);
        ui.sizeDelta = _lockBaseSize * Mathf.Lerp(sizeMultiplier, 1f, t);
    }

    public Vector3 GetFireDirection()
    {
        if (LockedTarget == null)
            return _gunMuzzle.forward;

        Vector3 targetPos = LockedTarget.position;

        return (targetPos - _gunMuzzle.position).normalized;
    }
}
