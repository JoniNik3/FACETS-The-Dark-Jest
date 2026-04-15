using UnityEngine;

public class QuitHandler : MonoBehaviour
{
    [SerializeField] private InputReader _input;

    private void OnEnable()
    {
        if (_input != null) _input._OnQuitPressed += QuitGame;
    }

    private void OnDisable()
    {
        if (_input != null) _input._OnQuitPressed -= QuitGame;
    }

    private void QuitGame()
    {
        Debug.Log("Выход из игры...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}