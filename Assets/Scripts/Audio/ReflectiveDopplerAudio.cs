using UnityEngine;

[RequireComponent(typeof(AudioSource), typeof(AudioLowPassFilter), typeof(AudioEchoFilter))]
public class ReflectiveDopplerAudio : MonoBehaviour
{
    [HideInInspector] public LayerMask _worldMask;
    [HideInInspector] public int _maxBounces = 2;
    [HideInInspector] public int _searchRays;
    [HideInInspector] public float _energyLossPerBounce, _diffractionPenalty;
    [HideInInspector] public float _baseVolume, _basePitch, _minDistance, _maxRayDistance;
    [HideInInspector] public float _dopplerIntensity;

    [HideInInspector] public bool _useFlyBy;
    [HideInInspector] public AudioClip _flyByClip;
    [HideInInspector] public float _flyByTriggerRadius;
    [HideInInspector] public float _flyByVolume;

    private AudioSource _source;
    private AudioLowPassFilter _lowPass;
    private AudioEchoFilter _echo;
    private Transform _player;
    private float _lastPathDist;
    private bool _isInitialized = false;
    private bool _flyByPlayed = false;

    void Awake()
    {
        _source = GetComponent<AudioSource>();
        _lowPass = GetComponent<AudioLowPassFilter>();
        _echo = GetComponent<AudioEchoFilter>();

        Physics.queriesHitBackfaces = true;
        _source.volume = 0;
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p)
        {
            _player = p.transform;
            _lastPathDist = Vector3.Distance(transform.position, _player.position);
        }
    }

    void Update()
    {
        if (!_player) return;

        Vector3 toPlayer = _player.position - transform.position;
        float directDist = toPlayer.magnitude;

        if (_useFlyBy && !_flyByPlayed && _flyByClip != null)
        {
            float approachSpeed = _lastPathDist - directDist;

            if (directDist <= _flyByTriggerRadius && approachSpeed < 0)
            {
                _flyByPlayed = true;

                GameObject tempGO = new GameObject("FlyBy_Effect");
                tempGO.transform.position = transform.position;
                AudioSource aSource = tempGO.AddComponent<AudioSource>();

                aSource.clip = _flyByClip;
                aSource.spatialBlend = 1f;
                aSource.outputAudioMixerGroup = _source.outputAudioMixerGroup;

                aSource.volume = _flyByVolume;

                aSource.Play();
                Destroy(tempGO, _flyByClip.length + 0.1f);
            }
        }

        if (directDist > _maxRayDistance) { _source.volume = 0; return; }

        float distEnergy = 0f;
        if (directDist <= _minDistance) distEnergy = 1f;
        else
        {
            float ratio = (directDist - _minDistance) / (_maxRayDistance - _minDistance);
            distEnergy = Mathf.Pow(1f - Mathf.Clamp01(ratio), 3f);
        }
        distEnergy *= _baseVolume;

        float finalDist = directDist;
        float finalEnergy = distEnergy;
        float targetCutoff = 22000f;
        float targetWetMix = 0f;

        bool clear = !Physics.Raycast(transform.position, toPlayer.normalized, directDist, _worldMask);

        if (clear)
        {
            ResetAcoustics(distEnergy);
        }
        else
        {
            int bounces = CalculatePath(directDist, out finalDist);

            if (bounces <= _maxBounces)
            {
                finalEnergy = distEnergy * Mathf.Pow(1f - _energyLossPerBounce, bounces);
                targetCutoff = 22000f - (bounces * _diffractionPenalty);
                targetWetMix = 0.5f;
            }
            else
            {
                float occlusionFactor = Mathf.Lerp(0.15f, 0.02f, directDist / _maxRayDistance);
                finalEnergy = distEnergy * occlusionFactor;
                targetCutoff = Mathf.Lerp(800f, 300f, directDist / _maxRayDistance);
                targetWetMix = 0.1f;
            }

            _source.volume = Mathf.Lerp(_source.volume, finalEnergy, Time.deltaTime * 5f);
            _lowPass.cutoffFrequency = Mathf.Lerp(_lowPass.cutoffFrequency, Mathf.Max(targetCutoff, 300f), Time.deltaTime * 5f);
            _echo.wetMix = Mathf.Lerp(_echo.wetMix, targetWetMix, Time.deltaTime * 5f);
        }

        _echo.delay = Mathf.Clamp(((finalDist - directDist) / 343f) * 1000f, 1f, 100f);

        if (_lastPathDist > 0)
        {
            float deltaTime = Time.deltaTime;
            if (deltaTime > 0)
            {
                float pathVelocity = (_lastPathDist - finalDist) / deltaTime;
                float shift = (343f + (pathVelocity * _dopplerIntensity)) / 343f;
                _source.pitch = Mathf.Lerp(_source.pitch, _basePitch * Mathf.Clamp(shift, 0.5f, 2.0f), deltaTime * 15f);
            }
        }
        _lastPathDist = finalDist;
        _isInitialized = true;
    }

    private void ResetAcoustics(float energy)
    {
        _source.volume = Mathf.Lerp(_source.volume, energy, Time.deltaTime * 8f);
        _lowPass.cutoffFrequency = Mathf.Lerp(_lowPass.cutoffFrequency, 22000f, Time.deltaTime * 8f);
        _echo.wetMix = Mathf.Lerp(_echo.wetMix, 0f, Time.deltaTime * 8f);
    }

    int CalculatePath(float directDist, out float pathDist)
    {
        pathDist = directDist;
        int bestB = _maxBounces + 1;
        Vector3 dirToPlayer = (_player.position - transform.position).normalized;
        Quaternion lookRot = Quaternion.LookRotation(dirToPlayer);

        for (int i = 0; i < _searchRays; i++)
        {
            float angle = i * 2.399963f;
            float spread = 1.5f;
            float r = Mathf.Sqrt(i) / Mathf.Sqrt(_searchRays) * spread;
            Vector3 localRayDir = new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r, 1).normalized;
            Vector3 worldRayDir = (lookRot * localRayDir).normalized;

            if (Trace(transform.position, worldRayDir, 0, out float d) is int b && b <= _maxBounces)
            {
                if (b < bestB) { bestB = b; pathDist = d; }
            }
        }
        return bestB;
    }

    int Trace(Vector3 start, Vector3 dir, int depth, out float dist)
    {
        dist = 0;
        if (depth >= _maxBounces) return _maxBounces + 1;
        Ray ray = new Ray(start, dir);
        if (Physics.Raycast(ray, out RaycastHit hit, _maxRayDistance, _worldMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.distance < 0.001f) return _maxBounces + 1;
            Vector3 toP = _player.position - hit.point;
            if (!Physics.Raycast(hit.point + hit.normal * 0.005f, toP.normalized, toP.magnitude, _worldMask))
            {
                dist = hit.distance + toP.magnitude;
                return depth + 1;
            }
            Vector3 refl = Vector3.Reflect(dir, hit.normal);
            int res = Trace(hit.point + hit.normal * 0.005f, refl, depth + 1, out float nD);
            dist = hit.distance + nD;
            return res;
        }
        return _maxBounces + 1;
    }
}