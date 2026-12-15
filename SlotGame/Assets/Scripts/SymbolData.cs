using UnityEngine;

[CreateAssetMenu(fileName = "NewSymbol", menuName = "SlotGame/Symbol Data")]
public class SymbolData : ScriptableObject
{
    public string symbolName;
    public Sprite icon;
    public int payoutMultiplier = 5;
    public bool isWild = false;
}