using Player.Controllers;
using UI;
using UnityEngine;

namespace Objectives
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(AudioSource))]
    public sealed class Door: MonoBehaviour
    {
        [SerializeField] private GameObject mistletoeDeliveredDoorPrefab;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private DoorCounter doorCounter;
        
        private bool _isDelivered;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isDelivered) return;
            other.TryGetComponent(out InventoryController inventoryController);
            if (!inventoryController.HasMistletoe()) return;
            inventoryController.Deliver();
            SetActive();
            doorCounter.AddAmount();
        }

        private void SetActive()
        {
            AudioSource.PlayClipAtPoint(audioSource.clip, transform.position);
            Instantiate(mistletoeDeliveredDoorPrefab, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}