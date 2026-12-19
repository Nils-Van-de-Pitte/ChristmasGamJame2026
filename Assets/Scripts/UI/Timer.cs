using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class Timer: MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timerText;
        private float elapsedTimer = 300;

        private void Update()
        {
            elapsedTimer -= Time.deltaTime;
            timerText.text = elapsedTimer.ToString("F0");
        }
    }
}