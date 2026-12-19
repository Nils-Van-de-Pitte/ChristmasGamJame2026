using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class Timer: MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timerText;
        
        [SerializeField] GameController gameController;
        
        public float elapsedTime = 5;

        private bool _timeExpired;
        
        private void Update()
        {
            elapsedTime -= Time.deltaTime;
            timerText.text = elapsedTime.ToString("F0");
            if (elapsedTime > 0 && !_timeExpired) return;
            _timeExpired = true;
            gameController.GameOver();
        }
    }
}