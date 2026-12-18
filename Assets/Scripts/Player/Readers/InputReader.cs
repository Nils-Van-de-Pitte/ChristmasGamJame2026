using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Readers
{
    public sealed class InputReader: MonoBehaviour
    {
        private InputAction _jump;
        private InputAction _move;
        
        public Vector2 Move { get; private set; }
        public bool JumpIsPressed { get; private set; }

        private void Awake()
        {
            _move = InputSystem.actions.FindAction("Move");
            _jump = InputSystem.actions.FindAction("Jump");
        }

        private void Update()
        {
            Move = _move.ReadValue<Vector2>();
            JumpIsPressed = _jump.WasPressedThisFrame();
        }
    }
}