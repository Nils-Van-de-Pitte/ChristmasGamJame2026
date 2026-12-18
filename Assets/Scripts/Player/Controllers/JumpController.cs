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
        private const string WallLayerNotSetMessage = "Wall Layer must be set";
        
        [Header("Jump Settings")]
        [Tooltip("How much force per second to jump.")]
        [SerializeField] [Min(0)] private float jumpForce = 10f;
        [Header("Wall Jump Settings")]
        [Tooltip("How much force is applied when jumping away from the wall.")]
        [SerializeField] [Min(0)] private float wallJumpForce = 10f;
        [Tooltip("The angle the player is pushing away from the wall.")]
        [SerializeField] [Min(0)] private float wallJumpAngle = 45f;
        [Header("Layers")]
        [Tooltip("Layer used to detect what the ground is.")]
        [SerializeField] private LayerMask groundLayer;
        [Tooltip("Layer used to detect what the wall is.")]
        [SerializeField] private LayerMask wallLayer;
        
        private Rigidbody2D _rb;
        private InputReader _inputReader;
        
        private int _currentAmountOfJumps;
        private const int MaxAmountOfJumps = 2;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _inputReader = GetComponent<InputReader>();
            if (groundLayer == 0) throw new ArgumentException(GroundLayerNotSetMessage);
            if (wallLayer == 0) throw new ArgumentException(WallLayerNotSetMessage);
        }

        private void Start()
        {
            _rb.gravityScale = 3f;
        }

        private void Update()
        {
            if (!_inputReader.JumpIsPressed) return;
            Jump();
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer != LayerMask.NameToLayer(groundLayer.ToString()))
            {
                if (isOnWall(other))
                {
                    Debug.Log("Wall hit!");
                    _rb.gravityScale = 0f;
                }
            }
            // Reset the jump amount when hitting a collider with the ground layer
            _currentAmountOfJumps = 0; 
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (!isOnWall(collision)) return;
            Debug.Log("Leaving wall!");
            _rb.gravityScale = 3f;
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

        private bool isOnWall(Collision2D collision)
        {
            return collision.gameObject.layer == LayerMask.NameToLayer(wallLayer.ToString());
        }
    }
}