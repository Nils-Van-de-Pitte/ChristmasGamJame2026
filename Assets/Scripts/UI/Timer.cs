using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class Timer: MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] GameManager gameManager;
        [SerializeField] private float elapsedTime = 5f;

        private bool _timeExpired;
        
        private void Update()
        {
            elapsedTime -= Time.deltaTime;
            timerText.text = elapsedTime.ToString("F0");
            if (elapsedTime > 0.0f || _timeExpired) return;
            _timeExpired = true;
            Debug.Log("Game Over");
            gameManager.GameOver();
        }

        public void DeductTime(float amount)
        {
            elapsedTime -= amount;
        }
    }
}