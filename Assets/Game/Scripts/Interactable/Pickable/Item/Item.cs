using UnityEngine;
using UnityEngine.Events;

public class Item : MonoBehaviour, IInteractable, IPickable
{
    [SerializeField]
    private ItemData _data;

    public UnityEvent OnItemPicked;

    public string Name => _data.Name;

    [ContextMenu("Interact Item")]
    public void Interact(PlayerCharacter player)
    {
        Pickup(player);
    }

    public virtual void Pickup(PlayerCharacter player)
    {
        //pickup item to inventory
        ItemData newData = new ItemData(_data.ID, _data.Name);
        player.Inventory.AddItems(newData);
        OnItemPicked?.Invoke();
        Destroy(gameObject);
    }
}
