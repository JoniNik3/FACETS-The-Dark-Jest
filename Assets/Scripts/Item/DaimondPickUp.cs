using System;
using UnityEngine;
using static UnityEngine.Rendering.STP;

public class DaimondPickUp : ItemPickup
{
    public override string _ItemName => "Daimond";
    public override int _Points => 1;

    [SerializeField] private GameObject _pickUpEffectPrefab;

    public Action<ItemPickup> _OnItemPickedUp;

    public override void OnPickedUp()
    {
        GameEvents.SendRequestAddScore(_Points);
        GameEvents.SendCrystalPickupSound(transform.position);
        ShowPickUpEffect();

        // Ќаходим контроллер на камере и запускаем вспышку
        var effect = Camera.main.GetComponent<ScreenEffectController>();
        if (effect != null) effect.TriggerFlash();
    }

    private void OnTriggerEnter(Collider other)
    {

        if (IsValidTarget(other))
        {
            this.OnPickedUp();
            Destroy(this.gameObject);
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
