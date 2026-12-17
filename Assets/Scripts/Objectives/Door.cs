using Player.Controllers;
using UnityEngine;

namespace Objectives
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Door: MonoBehaviour
    {
        private Renderer _renderer;
        private bool _isDelivered;

        private void Awake()
        {
            _renderer = GetComponentInChildren<Renderer>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isDelivered) return;
            if (!other.CompareTag("Player")) return;
            other.TryGetComponent(out InventoryController inventoryController);
            if (!inventoryController.HasMistletoe()) return;
            inventoryController.Deliver();
            _renderer.material.color = Color.green;
            _isDelivered = true;
        }
    }
}