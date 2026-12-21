using System.Collections;
using UnityEngine;
using Timer = UI.Timer;

namespace Obstacles
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(AudioSource))]
    public sealed class DamageBlock: MonoBehaviour
    {
        private const float DamageDelay = 0.5f;
        private bool _canBeDamaged = true;
        
        [SerializeField] private Timer timer;
        [SerializeField] private AudioSource damageAudioSource;

        private void Awake()
        {
            damageAudioSource = GetComponent<AudioSource>();
        }

        private void OnCollisionStay2D(Collision2D other)
        {
            if (!_canBeDamaged) return;
            other.gameObject.TryGetComponent(out SpriteRenderer spriteRenderer);
            timer.DeductTime(10f);
            PlayDamageSound();
            StartCoroutine(DamageDelayRoutine(spriteRenderer));
        }
        
        private IEnumerator DamageDelayRoutine(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.color = Color.red;
            _canBeDamaged = false;
            yield return new WaitForSeconds(DamageDelay);
            _canBeDamaged = true;
            spriteRenderer.color = Color.white;
        }
        private void PlayDamageSound()
        {
           damageAudioSource.Play(); 
        }
    }
}