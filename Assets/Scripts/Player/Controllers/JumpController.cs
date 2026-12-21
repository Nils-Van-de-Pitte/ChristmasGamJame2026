using System;
using Player.Readers;
using UnityEngine;

namespace Player.Controllers
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(InputReader))]
    [RequireComponent(typeof(AudioSource))]
    public sealed class JumpController: MonoBehaviour
    {
        private static readonly int YVelocity = Animator.StringToHash("yVelocity");
        private static readonly int IsJumping = Animator.StringToHash("IsJumping");
        private static readonly int IsOnWall = Animator.StringToHash("IsOnWall");

        private const string GroundLayerNotSetMessage = "Ground Layer must be set";
        private const string WallLayerNotSetMessage = "Wall Layer must be set";
        
        [Header("Jump Settings")]
        [Tooltip("How much force per second to jump.")]
        [SerializeField] [Min(0)] private float jumpForce = 10f;
        [Header("Wall Jump Settings")]
        [SerializeField] private float slideSpeed = 1f;
        [Header("Layers")]
        [Tooltip("Layer used to detect what the ground is.")]
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private LayerMask wallLayer;
        [Header("Animator Settings")]
        [SerializeField] private Animator animator;
        [Header("Sound Reader")]
        [SerializeField] private AudioSource jumpAudioSource;
        
        private Rigidbody2D _rb;
        private InputReader _inputReader;
        
        private int _currentAmountOfJumps;
        private const int MaxAmountOfJumps = 2;
        private bool _isHanging;
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _inputReader = GetComponent<InputReader>();
            jumpAudioSource = GetComponent<AudioSource>();
            if (groundLayer == 0) throw new ArgumentException(GroundLayerNotSetMessage);
            if (wallLayer == 0) throw new ArgumentException(WallLayerNotSetMessage);
        }

        private void Start()
        {
            _rb.gravityScale = 3f;
        }

        private void Update()
        {
            animator.SetFloat(YVelocity, _rb.linearVelocityY);
            if (!_inputReader.JumpIsPressed) return;
            if (_currentAmountOfJumps >= MaxAmountOfJumps) return;
            Jump();
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (!IsJumpResetLayer(other)) return;
            // Reset the jump amount when hitting a collider with the ground layer
            _currentAmountOfJumps = 0;
            if (!isOnWall(other)) return;
            animator.SetBool(IsOnWall, true);
            animator.SetBool(IsJumping, false);
        }

        private void OnCollisionStay2D(Collision2D other)
        {
            if (!isOnWall(other)) return;
            _rb.linearVelocity = new Vector2(_rb.linearVelocityX, Mathf.Clamp(
                _rb.linearVelocityY, -slideSpeed, float.MaxValue));
        }

        private void OnCollisionExit2D(Collision2D other)
        {
            if (!isOnWall(other)) return;
            animator.SetBool(IsOnWall, false);
            animator.SetBool(IsJumping, true);
        }

        /// <summary>
        /// Launch the player object in the air by the amount of the jumpForce.
        /// This will also keep track of the amount of jump the player has done with a max of 2 before hitting the ground.
        /// </summary>
        /// <remarks>The amount of jumps can be set using the MaxAmountOfJumps constant. Default is set to 2</remarks>
        private void Jump()
        {
            if (_currentAmountOfJumps == 1)
            {
                jumpAudioSource.Play();
            }
            _currentAmountOfJumps++;
            _rb.linearVelocity = new Vector2(_rb.linearVelocityX, jumpForce);
            animator.SetBool(IsJumping, true);
        }

        private bool isOnWall(Collision2D collision)
        {
            if (collision.gameObject.layer != LayerMask.NameToLayer(wallLayer.ToString())) return false;
            animator.SetBool(IsOnWall, true);
            return true;
        }

        private bool IsJumpResetLayer(Collision2D collision)
        {
            if (collision.gameObject.layer != LayerMask.NameToLayer(groundLayer.ToString())
                && collision.gameObject.layer != LayerMask.NameToLayer(wallLayer.ToString())) return false;
            animator.SetBool(IsJumping, false);
            return true;
        }
    }
}