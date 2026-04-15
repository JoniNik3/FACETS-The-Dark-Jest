using UnityEngine;

public abstract class ItemPickup : MonoBehaviour
{
    public abstract string _ItemName { get; }
    public abstract int _Points { get; }


    public abstract void OnPickedUp();
}
