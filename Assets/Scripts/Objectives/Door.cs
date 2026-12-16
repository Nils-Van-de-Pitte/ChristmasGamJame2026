using System;
using UnityEngine;

namespace Objectives
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Door: MonoBehaviour
    {
        private Renderer _renderer;

        private void Awake()
        {
            _renderer = GetComponentInChildren<Renderer>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _renderer.material.color = Color.green;
        }
    }
}