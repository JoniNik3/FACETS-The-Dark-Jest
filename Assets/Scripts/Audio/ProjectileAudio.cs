using UnityEngine;

[RequireComponent(typeof(AudioSource), typeof(AudioLowPassFilter))]
public class ProjectileAudio : MonoBehaviour
{
    [Header("Obstacle Detection")]
    [SerializeField] private LayerMask _obstacleMask;
    [SerializeField] private float _muffledCutoff = 1000f;
    [SerializeField] private float _clearCutoff = 22000f;

    [Header("Doppler & Distance")]
    [SerializeField][Range(0, 5)] private float _dopplerLevel = 2f;
    [SerializeField] private float _maxDistance = 10f;
    [SerializeField] private float _minDistance = 1f;
    [SerializeField] private float _baseVolume = 1f;

    private AudioSource _source;
    private AudioLowPassFilter _lowPass;
    private Transform _player;

    void Awake()
    {
        _source = GetComponent<AudioSource>();
        _lowPass = GetComponent<AudioLowPassFilter>();

        _source.spatialBlend = 1f;
        _source.dopplerLevel = _dopplerLevel;

        _source.rolloffMode = AudioRolloffMode.Linear;
        _source.minDistance = _minDistance;
        _source.maxDistance = _maxDistance;
    }

    void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj) _player = playerObj.transform;
    }

    void Update()
    {
        if (_player == null) return;

        float dist = Vector3.Distance(transform.position, _player.position);

        if (dist > _maxDistance)
        {
            _source.volume = 0;
            return;
        }

        float volRatio = 1f - Mathf.InverseLerp(_minDistance, _maxDistance, dist);
        _source.volume = volRatio * _baseVolume;

        HandleOcclusion(dist);
    }

    private void HandleOcclusion(float currentDist)
    {
        Vector3 targetPos = _player.position + Vector3.up * 1.5f;
        Vector3 dir = targetPos - transform.position;

        bool blocked = Physics.Raycast(transform.position, dir.normalized, out RaycastHit hit, currentDist, _obstacleMask);
        bool isMuffled = blocked && !hit.transform.CompareTag("Player");

        float targetFreq = isMuffled ? _muffledCutoff : _clearCutoff;
        _lowPass.cutoffFrequency = Mathf.Lerp(_lowPass.cutoffFrequency, targetFreq, Time.deltaTime * 10f);

        Debug.DrawLine(transform.position, targetPos, isMuffled ? Color.red : Color.green);
    }
}