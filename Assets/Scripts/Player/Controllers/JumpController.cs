using System;
using Player.Readers;
using UnityEngine;

namespace Player.Controllers
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(InputReader))]
    public sealed class JumpController: MonoBehaviour
    {
        private const string GroundLayerNotSetMessage = "Ground Layer must be set";
        
        [Header("Jump Settings")]
        [Tooltip("How much force per second to jump")]
        [SerializeField] [Min(0)] private float jumpForce = 10f;
        [Header("Layers")]
        [Tooltip("Layer used to detect what the ground is")]
        [SerializeField] private LayerMask groundLayer;
        
        private Rigidbody2D _rb;
        private InputReader _inputReader;
        
        private int _currentAmountOfJumps;
        private const int MaxAmountOfJumps = 2;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _inputReader = GetComponent<InputReader>();
            if (groundLayer == 0) throw new ArgumentException(GroundLayerNotSetMessage);
        }

        private void Update()
        {
            if (!_inputReader.JumpIsPressed) return;
            Jump();
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer != LayerMask.NameToLayer(groundLayer.ToString())) return;
            Debug.Log("Ground hit");
            // Reset the jump amount when hitting a collider with the ground layer
            _currentAmountOfJumps = 0; 
        }
        
        /// <summary>
        /// Launch the player object in the air by the amount of the jumpForce.
        /// This will also keep track of the amount of jump the player has done with a max of 2 before hitting the ground.
        /// </summary>
        /// <remarks>The amount of jumps can be set using the MaxAmountOfJumps constant. Default is set to 2</remarks>
        private void Jump()
        {
            if (_currentAmountOfJumps >= MaxAmountOfJumps) return;
            _currentAmountOfJumps++;
            _rb.linearVelocity = new Vector2(_rb.linearVelocityX, jumpForce);
        }
    }
}