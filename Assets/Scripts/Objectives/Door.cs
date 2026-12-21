using Player.Controllers;
using UnityEngine;

namespace Objectives
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Door: MonoBehaviour
    {
        [SerializeField] private GameObject mistletoeDeliveredDoorPrefab;
        private bool _isDelivered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isDelivered) return;
            other.TryGetComponent(out InventoryController inventoryController);
            if (!inventoryController.HasMistletoe()) return;
            inventoryController.Deliver();
            SetActive();
        }

        private void SetActive()
        {
            Instantiate(mistletoeDeliveredDoorPrefab, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}