using System;
using UnityEngine;

namespace Player.Controllers
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class MovementController: MonoBehaviour
    {
        private const string GroundLayerNotSetMessage = "Ground Layer must be set";
        
        [Header("Movement Settings")]
        [SerializeField] [Min(0)] private float moveSpeed = 9f;
        [SerializeField] [Min(0)] private float jumpForce = 10f;
        [Header("Layers")]
        [SerializeField] private LayerMask groundLayer;
        
        private Rigidbody2D _rb;
        
        private bool _isGrounded;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            if (groundLayer == 0) throw new ArgumentException(GroundLayerNotSetMessage);
        }

        private void Start()
        {
            _isGrounded = true;
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        private void Update()
        {
            _rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * moveSpeed, _rb.linearVelocity.y);
            if (!Input.GetKey(KeyCode.Space)) return;
            Jump();
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer != LayerMask.NameToLayer(groundLayer.ToString())) return;
            _isGrounded = true;
        }

        private void Jump()
        {
            if (!_isGrounded) return;
            _rb.linearVelocity = new Vector2(_rb.linearVelocityX, jumpForce);
            _isGrounded = false;
        }
    }
}