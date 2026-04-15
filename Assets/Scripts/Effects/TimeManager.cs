using UnityEngine;
using System.Collections;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        GameObject timeObject = new GameObject("GlobalTimeManager");
        Instance = timeObject.AddComponent<TimeManager>();
        DontDestroyOnLoad(timeObject);
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void DoSlowMotion(float duration, float timeScale)
    {
        Debug.Log("Замедление");
        StopAllCoroutines();
        StartCoroutine(SlowMotionRoutine(duration, timeScale));
    }

    private IEnumerator SlowMotionRoutine(float duration, float timeScale)
    {
        Time.timeScale = timeScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }
}