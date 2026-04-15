using UnityEngine;

public class GlobalShaderTime : MonoBehaviour
{
    void Start()
    {
        Shader.SetGlobalFloat("_GlobalUnscaledTime", 0);
    }

    void Update()
    {
        Shader.SetGlobalFloat("_GlobalUnscaledTime", Time.unscaledTime);
    }
}