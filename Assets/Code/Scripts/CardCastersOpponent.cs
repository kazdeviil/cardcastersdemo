using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/CardCastersOpponent")]
public class CardCastersOpponent : ScriptableObject
{
    public string Name;
    public int ResetRange;
    public int ChanceForHigher;
    public Cards[] Deck;

    // needs sprite
}
