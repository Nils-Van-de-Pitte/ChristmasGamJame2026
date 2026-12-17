using UnityEngine;

namespace Player.Controllers
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class MovementController: MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] [Min(0)] private float moveSpeed = 9f;
        
        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        private void FixedUpdate()
        {
            _rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * moveSpeed, _rb.linearVelocity.y);
        }
    }
}