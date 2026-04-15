using UnityEngine;

[RequireComponent(typeof(AudioSource), typeof(AudioLowPassFilter))]
public class AreaSmartAmbience : MonoBehaviour
{
    [Header("Area Settings")]
    [SerializeField] private Collider areaCollider;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Volume & Distance")]
    [SerializeField] private float maxVolume = 1f;
    [SerializeField] private float minDistance = 3f;
    [SerializeField] private float maxDistance = 20f;

    [Header("Audio Fidelity")]
    [SerializeField] private float clearCutoff = 22000f;
    [SerializeField] private float muffledCutoff = 1200f;
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Optimization")]
    [Range(1, 10)][SerializeField] private int logicSkipFrames = 5;

    private AudioSource _source;
    private AudioLowPassFilter _lowPass;
    private Transform _player;
    private int _frameCounter;
    private Vector3 _targetPoint;
    private float _targetCutoff;

    void Awake()
    {
        _source = GetComponent<AudioSource>();
        _lowPass = GetComponent<AudioLowPassFilter>();

        _source.spatialBlend = 1f;
        _source.spread = 60f;
        _source.rolloffMode = AudioRolloffMode.Linear;
        _source.maxDistance = maxDistance;

        _targetCutoff = clearCutoff;
    }

    void Start()
    {
        var pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj) _player = pObj.transform;
        if (areaCollider) _targetPoint = areaCollider.bounds.center;
    }

    void Update()
    {
        if (_player == null || areaCollider == null) return;

        transform.position = Vector3.Lerp(transform.position, _targetPoint, Time.deltaTime * smoothSpeed);
        _lowPass.cutoffFrequency = Mathf.Lerp(_lowPass.cutoffFrequency, _targetCutoff, Time.deltaTime * smoothSpeed);

        _frameCounter++;
        if (_frameCounter < logicSkipFrames) return;
        _frameCounter = 0;

        Vector3 closestPoint;
        if (areaCollider is BoxCollider || areaCollider is SphereCollider || areaCollider is CapsuleCollider || (areaCollider is MeshCollider mesh && mesh.convex))
        {
            closestPoint = areaCollider.ClosestPoint(_player.position);
        }
        else
        {
            closestPoint = areaCollider.bounds.ClosestPoint(_player.position);
        }

        Bounds b = areaCollider.bounds;
        closestPoint.x = Mathf.Clamp(closestPoint.x, b.min.x, b.max.x);
        closestPoint.y = Mathf.Clamp(closestPoint.y, b.min.y, b.max.y);
        closestPoint.z = Mathf.Clamp(closestPoint.z, b.min.z, b.max.z);

        Vector3 dirToPlayer = _player.position - closestPoint;
        if (dirToPlayer.magnitude < 1.5f)
        {
            closestPoint -= dirToPlayer.normalized * 1f;
        }

        _targetPoint = closestPoint;

        float dist = Vector3.Distance(_player.position, transform.position);

        if (dist > maxDistance + 5f)
        {
            _source.volume = 0;
            return;
        }

        float volRatio = 1f - Mathf.InverseLerp(minDistance, maxDistance, dist);
        _source.volume = volRatio * maxVolume;

        if (_source.volume > 0.01f)
        {
            HandleOcclusionLogic();
        }
    }

    private void HandleOcclusionLogic()
    {
        Vector3 startPos = transform.position + Vector3.up * 0.2f;
        Vector3 targetPos = _player.position + Vector3.up * 1.5f;
        Vector3 dir = targetPos - startPos;
        float dist = dir.magnitude;

        bool blocked = Physics.Raycast(startPos, dir, out RaycastHit hit, dist, obstacleMask);
        bool isMuffled = blocked && !hit.transform.CompareTag("Player");

        _targetCutoff = isMuffled ? muffledCutoff : clearCutoff;

        Debug.DrawLine(startPos, targetPos, isMuffled ? Color.red : Color.green, (Time.deltaTime * logicSkipFrames));
    }
}