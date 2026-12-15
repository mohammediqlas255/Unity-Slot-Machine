using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    [Header("Reel Slots (Top, Center, Bottom)")]
    public RectTransform[] slotTransforms;
    public Image[] slotImages;

    [Header("Settings")]
    public float spinSpeed = 1800f;
    private float slotSpacing = 200f;
    private float boundaryY = -300f;

    public bool IsSpinning { get; private set; }

    public void InitializeReel(List<SymbolData> availableSymbols)
    {
        for (int i = 0; i < slotImages.Length; i++)
        {
            slotImages[i].sprite = availableSymbols[Random.Range(0, availableSymbols.Count)].icon;
        }
    }

    public void StartSpin(SymbolData targetSymbol, List<SymbolData> allSymbols, float duration)
    {
        if (!IsSpinning)
        {
            StartCoroutine(SpinRoutine(targetSymbol, allSymbols, duration));
        }
    }

    private IEnumerator SpinRoutine(SymbolData targetSymbol, List<SymbolData> allSymbols, float duration)
    {
        IsSpinning = true;
        float elapsed = 0f;

        // 1. Fast continuous downward scroll
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            for (int i = 0; i < slotTransforms.Length; i++)
            {
                Vector2 pos = slotTransforms[i].anchoredPosition;
                pos.y -= spinSpeed * Time.deltaTime;

                if (pos.y <= boundaryY)
                {
                    pos.y += slotSpacing * slotTransforms.Length;
                    slotImages[i].sprite = allSymbols[Random.Range(0, allSymbols.Count)].icon;
                }
                slotTransforms[i].anchoredPosition = pos;
            }
            yield return null;
        }

        // 2. Place target symbol on Center slot (index 1)
        slotImages[0].sprite = allSymbols[Random.Range(0, allSymbols.Count)].icon;
        slotImages[1].sprite = targetSymbol.icon;
        slotImages[2].sprite = allSymbols[Random.Range(0, allSymbols.Count)].icon;

        float overshoot = 35f;
        float settleDuration = 0.2f;
        float settleTimer = 0f;

        // 3. Smooth ease-out bounce into center alignment
        while (settleTimer < settleDuration)
        {
            settleTimer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, settleTimer / settleDuration);
            float offset = Mathf.Lerp(overshoot, 0f, t);

            slotTransforms[0].anchoredPosition = new Vector2(0, slotSpacing + offset);
            slotTransforms[1].anchoredPosition = new Vector2(0, 0 + offset);
            slotTransforms[2].anchoredPosition = new Vector2(0, -slotSpacing + offset);
            yield return null;
        }

        IsSpinning = false;
    }
}