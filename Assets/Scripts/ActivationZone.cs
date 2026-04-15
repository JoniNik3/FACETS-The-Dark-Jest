using UnityEngine;

public class ActivationZone : MonoBehaviour
{
    public delegate void ActivationHandler(bool isActive, Collider other);
    public event ActivationHandler _OnActivationChanged;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Игрок вошёл в зону активации");
            _OnActivationChanged?.Invoke(true, other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Игрок вышел из зоны активации");
            _OnActivationChanged?.Invoke(false, other);
        }
    }
}