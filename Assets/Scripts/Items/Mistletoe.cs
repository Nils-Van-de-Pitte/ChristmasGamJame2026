using System;
using Player.Controllers;
using UnityEngine;

namespace Items
{
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(AudioSource))]
    public sealed class Mistletoe: MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private float speed = 5f;
        [SerializeField] private float height = 0.5f;

        private Vector3 pos;
        
        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        private void Start()
        {
            pos = transform.position;
        }

        // Source: https://discussions.unity.com/t/how-to-make-an-object-move-up-and-down-on-a-loop/612962/18
        private void Update()
        {
            //calculate what the new Y position will be
            float newY = Mathf.Sin(Time.time * speed) * height + pos.y;
            //set the object’s Y to the new calculated Y
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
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