using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class MusicTrigger : MonoBehaviour
{
    private static MusicTrigger _currentActiveTrigger;

    [Header("Настройки входа в зону")]
    [SerializeField] private SoundType _newMusic;
    [SerializeField] private float _fadeDuration = 2.5f;

    [Header("Настройки после смерти (Опционально)")]
    [SerializeField] private bool _changeMusicOnDeath = false;
    [SerializeField] private SoundType _deathMusic;
    [SerializeField] private float _deathFadeDuration = 1.0f;

    [Header("Рандомный звук при смерти (Опционально)")]
    [SerializeField] private SoundType[] _deathSfxVariants;

    [Header("Опции работы триггера")]
    [SerializeField] private bool _destroyAfterUse = false;

    private bool _hasTriggered = false;

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        GameEvents.OnPlayerDie += HandlePlayerDie;
    }

    private void OnDestroy()
    {
        GameEvents.OnPlayerDie -= HandlePlayerDie;
        if (_currentActiveTrigger == this) _currentActiveTrigger = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _currentActiveTrigger = this;

            if (!_hasTriggered)
            {
                PlayMusic(_newMusic, _fadeDuration);
                _hasTriggered = true;

                if (_destroyAfterUse)
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    private void HandlePlayerDie()
    {

        _hasTriggered = false;

        if (_currentActiveTrigger != this) return;

        if (_deathSfxVariants != null && _deathSfxVariants.Length > 0)
        {
            int randomIndex = Random.Range(0, _deathSfxVariants.Length);
            SoundManager.Instance?.PlaySFX(_deathSfxVariants[randomIndex]);
        }

        if (_changeMusicOnDeath)
        {
            PlayMusic(_deathMusic, _deathFadeDuration);
        }

        Debug.Log($"[MusicTrigger] {gameObject.name} обработал смерть игрока как последний активный.");
    }

    private void PlayMusic(SoundType type, float duration)
    {
        SoundManager.Instance?.PlayMusic(type, duration);
    }
}