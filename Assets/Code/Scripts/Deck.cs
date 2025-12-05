using UnityEngine;

public class Deck : MonoBehaviour
{
    // comment from like a year later: holy fuck what was i on


    // 10 empty slots, should probably be a multidimensional array or some shit but i cba to work with that currently, can and should optimize tho
    public Cards[] CardDeck = new Cards[10];
    public bool[] ExhaustedCard = new bool[10];
    public bool[] OutCard = new bool[10];

    public BonusCard[] bonusCards = new BonusCard[5];
    public bool[] usedBonusCard = new bool[5];
}
