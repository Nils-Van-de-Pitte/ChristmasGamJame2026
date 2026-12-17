using Player.Controllers;
using UnityEngine;

namespace Items
{
    [RequireComponent(typeof(CircleCollider2D))]
    public sealed class Mistletoe: MonoBehaviour
    {

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            Debug.Log("Item collected");
            other.TryGetComponent(out InventoryController inventoryController);
            inventoryController.Add(gameObject);
            // TODO play collection sound
            Destroy(gameObject);
        }
    }
}