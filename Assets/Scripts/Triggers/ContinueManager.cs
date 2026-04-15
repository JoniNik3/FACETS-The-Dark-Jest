using UnityEngine;
using TMPro;
using System.Collections;

public class ContinueManager : MonoBehaviour
{
    [Header("References")]
    public InputReader _inputReader;
    public TextMeshProUGUI _pressAnyKeyText;

    [Header("Settings")]
    public float _delayBeforeInput = 1.0f;
    public float _blinkSpeed = 2.0f;

    public IEnumerator WaitForContinue()
    {

        if (_pressAnyKeyText != null)
        {
            _pressAnyKeyText.alpha = 0;
            _pressAnyKeyText.gameObject.SetActive(false);
        }

        yield return new WaitForSecondsRealtime(_delayBeforeInput);

        if (_pressAnyKeyText != null) _pressAnyKeyText.gameObject.SetActive(true);

        bool pressed = false;
        while (!pressed)
        {
            if (_pressAnyKeyText != null)
            {
                float alpha = (Mathf.Sin(Time.unscaledTime * _blinkSpeed) + 1f) / 2f;
                _pressAnyKeyText.alpha = alpha;
            }

            if (_inputReader._InteractValue > 0.1f || _inputReader._LastJumpPressedTime > (Time.time - 0.1f))
            {
                pressed = true;
            }

            yield return null;
        }

        if (_pressAnyKeyText != null) _pressAnyKeyText.gameObject.SetActive(false);
    }
}