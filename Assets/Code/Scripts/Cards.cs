using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/CardCastersCard")]
public class Cards : ScriptableObject
{
    public enum Rarity : int {Legendary = 0, Rare = 1, Uncommon = 2, Common = 3}

    public string CardName;
    public Sprite CardSprite;
    public Rarity CardRarity;
    public int Singing;
    public int Dancing;
    public int Magic;
    public int Taunting;

    public int[] Stats = new int[4];

    private void Awake()
    {
        Stats = new int[] { Singing, Dancing, Magic, Taunting };
    }
}
