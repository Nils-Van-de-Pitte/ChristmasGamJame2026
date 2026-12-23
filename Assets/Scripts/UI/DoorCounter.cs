using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class DoorCounter: MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI objectiveText;
        [SerializeField] GameManager gameManager;

        private const int TotalAmount = 6;
        private int currentAmount;

        private void Start()
        {
            objectiveText.text = "Deliver the mistletoe to the 6 doors";
        }

        private void Update()
        {
            if (TotalAmount != currentAmount) return;
            gameManager.Win();
        }

        public void AddAmount()
        {
            currentAmount++;
            int remainingDoors = TotalAmount - currentAmount;
            objectiveText.text = remainingDoors == 1 
                ? "Deliver the mistletoe to the last door" 
                : $"Deliver the mistletoe to the {remainingDoors} doors";
        }
    }
}