using UnityEngine;

public class Trigger : MonoBehaviour
{

    public bool _isPlayerInside;
    public GameObject _trigeredObject;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerInside = true;
            _trigeredObject = other.gameObject;

            Debug.Log("Trigger Enter");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerInside = false;
            _trigeredObject = null;
        }
    }
}
