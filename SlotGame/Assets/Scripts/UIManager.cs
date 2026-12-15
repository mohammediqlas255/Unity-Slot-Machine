using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI creditsText;
    public TextMeshProUGUI betText;
    public TextMeshProUGUI statusText;
    public Button spinButton;

    public void UpdateCredits(int amount) => creditsText.text = $"Credits: {amount}";
    public void UpdateBet(int amount) => betText.text = $"Bet: {amount}";
    public void UpdateStatus(string message) => statusText.text = message;
    public void SetSpinButtonInteractable(bool state) => spinButton.interactable = state;
}