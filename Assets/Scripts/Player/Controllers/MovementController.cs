using Player.Readers;
using UnityEngine;

namespace Player.Controllers
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(InputReader))]
    public sealed class MovementController: MonoBehaviour
    {
        private static readonly int XVelocity = Animator.StringToHash("xVelocity");

        [Header("Movement Settings")]
        [SerializeField] [Min(0)] private float moveSpeed = 9f;
        [SerializeField] private Animator animator;
        
        private SpriteRenderer _renderer;
        private InputReader _inputReader;
        private Rigidbody2D _rigidbody2D;
        
        private void Awake()
        {
            _inputReader = GetComponent<InputReader>();
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            _rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        private void FixedUpdate()
        {
            _rigidbody2D.linearVelocity = new Vector2(_inputReader.Move.x * moveSpeed, _rigidbody2D.linearVelocityY);
            animator.SetFloat(XVelocity, Mathf.Abs(_rigidbody2D.linearVelocityX));
            _renderer.flipX = _inputReader.Move.x > 0;
        }
    }
}