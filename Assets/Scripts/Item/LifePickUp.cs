using UnityEngine;

public class LifePickUp : ItemPickup
{
    public override string _ItemName => "Life";
    public override int _Points => 1;

    [SerializeField] private GameObject _pickUpEffectPrefab;

    public override void OnPickedUp()
    {
        GameEvents.SendRequestAddLife(_Points);
        GameEvents.SendCrestPickupSound(transform.position);
        ShowPickUpEffect();

        var effect = Camera.main.GetComponent<ScreenEffectCrest>();
        if (effect != null) effect.TriggerFlash();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsValidTarget(other))
        {
            OnPickedUp();
            Destroy(gameObject);
        }
    }

    protected virtual bool IsValidTarget(Collider other)
    {
        return other.CompareTag("Player");
    }

    private void ShowPickUpEffect()
    {
        if (_pickUpEffectPrefab != null)
        {
            Instantiate(_pickUpEffectPrefab, transform.position, Quaternion.identity);
        }
    }
}