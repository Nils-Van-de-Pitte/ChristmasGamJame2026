using UnityEngine;

namespace Player.Controllers
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class MovementController: MonoBehaviour
    {
        [Header("Movement Settings")]
        [Min(0)]
        [SerializeField] private float moveSpeed = 9f;
        
        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            _rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * moveSpeed, _rb.linearVelocity.y);
        }
    }
}