using Player.Controllers;
using UnityEngine;

namespace Items
{
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(AudioSource))]
    public sealed class Mistletoe: MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            AudioSource.PlayClipAtPoint(audioSource.clip, transform.position);
            other.TryGetComponent(out InventoryController inventoryController);
            inventoryController.Add(gameObject);
            Destroy(gameObject);
        }
    }
}