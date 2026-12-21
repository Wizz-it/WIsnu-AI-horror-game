using UnityEngine;

public class SightPerception : MonoBehaviour
{
    [SerializeField]
    private Transform _eyePosition;
    [SerializeField]
    private Transform _target;
    [SerializeField] 
    private float _memoryDuration = 2f;

    [SerializeField]
    private float _viewDistance = 10f;
    [SerializeField]
    private float _viewAngle = 70f;
    [SerializeField]
    private LayerMask _targetLayer;

    private float _lastSeenTime = -999f;

    public bool CanSeeTarget { get; private set; }
    public Vector3 LastSeenPosition { get; private set; }

    private void Update()
    {
        CanSeeTarget = CheckSight();
    }

    public bool CheckSight()
    {
        if (_target == null)
        {
            return false;
        }
        //cek jarak
        float distance = Vector3.Distance(_eyePosition.position, _target.position);
        if (distance > _viewDistance)
        {
            return false;
        }
        
        //cek FOV
        Vector3 dirToTarget = _target.position - _eyePosition.position;
        float angle = Vector3.Angle(_eyePosition.forward, dirToTarget);

        if (angle > _viewAngle * 0.5f)
        {
            return false;
        }

        //cek raycast
        bool isSeeTarget = Physics.Raycast(_eyePosition.position, dirToTarget.normalized, out RaycastHit hit, _viewDistance, _targetLayer);
        if (isSeeTarget == true )
        {
            if (hit.transform == _target)
            {
                LastSeenPosition = _target.position;
                _lastSeenTime = Time.time;
                return true;
            }
            
        }
        return Time.time - _lastSeenTime < _memoryDuration;
    }

    private void OnDrawGizmos()
    {
        if (_eyePosition == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        bool isSeeTarget = CheckSight();
        if (isSeeTarget == true)
        {
            Gizmos.color = Color.green;
        }

        Gizmos.DrawWireSphere(_eyePosition.position, _viewDistance);

        Vector3 left = Quaternion.Euler(0, -_viewAngle / 2, 0) * _eyePosition.forward;
        Vector3 right = Quaternion.Euler(0, _viewAngle / 2, 0) * _eyePosition.forward;
    
        Gizmos.DrawRay(_eyePosition.position, left * _viewDistance);
        Gizmos.DrawRay(_eyePosition.position, right * _viewDistance);
    }
}
