using System;
using UnityEngine;

namespace Player.Controllers
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class JumpController: MonoBehaviour
    {
        private const string GroundLayerNotSetMessage = "Ground Layer must be set";
        
        [Header("Jump Settings")]
        [SerializeField] [Min(0)] private float jumpForce = 10f;
        [Header("Layers")]
        [SerializeField] private LayerMask groundLayer;
        
        private Rigidbody2D _rb;
        
        private int _currentAmountOfJumps;
        private const int MaxAmountOfJumps = 2;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            if (groundLayer == 0) throw new ArgumentException(GroundLayerNotSetMessage);
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Space)) return;
            Jump();
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer != LayerMask.NameToLayer(groundLayer.ToString())) return;
            Debug.Log("Ground hit");
            _currentAmountOfJumps = 0;
        }

        private void Jump()
        {
            if (_currentAmountOfJumps >= MaxAmountOfJumps) return;
            _currentAmountOfJumps++;
            _rb.linearVelocity = new Vector2(_rb.linearVelocityX, jumpForce);
        }
    }
}