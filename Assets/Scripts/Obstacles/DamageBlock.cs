using System.Collections;
using UnityEngine;
using Timer = UI.Timer;

namespace Obstacles
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class DamageBlock: MonoBehaviour
    {
        private const float DamageDelay = 2f;
        private bool _canBeDamaged = true;
        
        [SerializeField] private Timer timer;
        
        private void OnCollisionStay2D(Collision2D _)
        {
            if (!_canBeDamaged) return;
            timer.DeductTime(10f);
            StartCoroutine(DamageDelayRoutine());
        }
        
        private IEnumerator DamageDelayRoutine()
        {
            _canBeDamaged = false;
            yield return new WaitForSeconds(DamageDelay);
            _canBeDamaged = true;
        }
    }
}