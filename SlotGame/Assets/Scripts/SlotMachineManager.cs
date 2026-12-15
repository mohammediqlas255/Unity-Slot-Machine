using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlotMachineManager : MonoBehaviour
{
    [Header("References")]
    public List<SymbolData> symbols;
    public ReelController[] reels;
    public UIManager uiManager;

    [Header("Economy")]
    public int startingCredits = 1000;
    public int betAmount = 50;

    private int currentCredits;
    private bool isRoundActive = false;

    private void Start()
    {
        currentCredits = startingCredits;
        uiManager.UpdateCredits(currentCredits);
        uiManager.UpdateBet(betAmount);
        uiManager.UpdateStatus("Press SPIN to play!");

        foreach (var reel in reels)
        {
            reel.InitializeReel(symbols);
        }
    }

    public void OnSpinButtonPressed()
    {
        if (isRoundActive || currentCredits < betAmount)
        {
            if (currentCredits < betAmount)
                uiManager.UpdateStatus("Not enough credits!");
            return;
        }

        StartCoroutine(PlaySpinRound());
    }

    public void IncreaseBet()
    {
        if (isRoundActive) return;
        betAmount = Mathf.Min(betAmount + 25, currentCredits);
        uiManager.UpdateBet(betAmount);
    }

    public void DecreaseBet()
    {
        if (isRoundActive) return;
        betAmount = Mathf.Max(25, betAmount - 25);
        uiManager.UpdateBet(betAmount);
    }

    public void SetBetAmount(int amount)
    {
        if (isRoundActive) return;
        betAmount = Mathf.Clamp(amount, 10, currentCredits);
        uiManager.UpdateBet(betAmount);
        uiManager.UpdateStatus($"Bet set to {betAmount}");
    }

    public void OnExitButtonPressed()
    {
        if (isRoundActive) return;
        uiManager.UpdateStatus("Thanks for playing! Close or refresh tab to exit.");
        uiManager.SetSpinButtonInteractable(false);
#if !UNITY_WEBGL
        Application.Quit();
#endif
    }

    private IEnumerator PlaySpinRound()
    {
        isRoundActive = true;
        uiManager.SetSpinButtonInteractable(false);

        // Deduct bet
        currentCredits -= betAmount;
        uiManager.UpdateCredits(currentCredits);
        uiManager.UpdateStatus("Spinning...");

        // RNG: Pick final symbol for each reel
        SymbolData[] results = new SymbolData[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            results[i] = symbols[Random.Range(0, symbols.Count)];
            // Stagger stop times: 1.0s, 1.4s, 1.8s
            reels[i].StartSpin(results[i], symbols, 1.0f + (i * 0.4f));
        }

        // Wait until all 3 reels stop
        yield return new WaitUntil(() => !reels[0].IsSpinning && !reels[1].IsSpinning && !reels[2].IsSpinning);

        EvaluateWin(results);

        isRoundActive = false;
        uiManager.SetSpinButtonInteractable(true);
    }

    private void EvaluateWin(SymbolData[] results)
    {
        // Find first non-wild symbol to match against
        SymbolData target = null;
        foreach (var sym in results)
        {
            if (!sym.isWild)
            {
                target = sym;
                break;
            }
        }

        if (target == null) target = results[0];

        bool isWin = true;
        foreach (var sym in results)
        {
            if (sym != target && !sym.isWild)
            {
                isWin = false;
                break;
            }
        }

        if (isWin)
        {
            int payout = betAmount * target.payoutMultiplier;
            currentCredits += payout;
            uiManager.UpdateCredits(currentCredits);
            uiManager.UpdateStatus($"WINNER! +{payout} Credits ({target.symbolName})");
        }
        else
        {
            uiManager.UpdateStatus("No match. Try again!");
        }
    }
}