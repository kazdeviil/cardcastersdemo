using System.Collections.Generic;
using UnityEngine;

public class CardOpponentAI : MonoBehaviour
{
    public Deck deck;
    public CardCastersLogic logic;
    public CardCastersOpponent me;
    public int SelectedCardIndex;

    public List<int> PlayableCards;

    public bool Defeated = false;
    public int resetRange;
    public int chanceForHigher;

    private void Start()
    {
        // sets references
        deck = GetComponent<Deck>();
        logic = GameObject.Find("GameHandler").GetComponent<CardCastersLogic>();

        resetRange = me.ResetRange;
        chanceForHigher = me.ChanceForHigher;
        for (int i = 0; i < deck.CardDeck.Length; i++)
        {
            deck.CardDeck[i] = me.Deck[i];
        }
    }

    public void CreatePlayable()
    {
        // adds index of valid cards to list
        PlayableCards.Clear();
        for (int i = 0; i < deck.ExhaustedCard.Length; i++)
        {
            if (!deck.ExhaustedCard[i] && !deck.OutCard[i])
            {
                PlayableCards.Add(i);
            }
        }
        SelectCard();
    }

    void SelectCard()
    {
        // need to optimize
        // selects card from valid card list
        int h = 0;
        if (PlayableCards.Count == 0)
        {
            for (int m = 0; m < deck.OutCard.Length; m++)
            {
                deck.ExhaustedCard[m] = false;
                if (deck.OutCard[m])
                {
                    deck.ExhaustedCard[m] = true;
                    h++;
                }
            }
            if (h == 10)
            {
                Debug.Log("Opponent out");
                Defeated = true;
            }
            else
            {
                CreatePlayable();
            }
        }
        else
        {
            int random = Random.Range(0, PlayableCards.Count);

            if (deck.CardDeck[PlayableCards[random]].Stats[logic.random] < resetRange)
            {
                Debug.Log("Hit");
                ResetCriteria(PlayableCards[random]);
            }
            else
            {
                ChosenCard(PlayableCards[random]);
            }
        }
    }
    void ResetCriteria(int ran)
    {
        // big brain ai dont wanna use low value cards
        // ive never coded an enemy ai before so i dont know if i did everything right... should probably change it if im being honest but it works for now
        bool run = true;
        if (run)
        {
            // if theres only one card, must play that card
            if (PlayableCards.Count > 1)
            {
                List<int> stats = new();
                for (int i = 0; i < PlayableCards.Count; i++)
                {
                    // if there are other cards in the deck with a higher or equal relevant value than the currently chosen card, adds to list
                    if (deck.CardDeck[PlayableCards[i]].Stats[logic.random] >= deck.CardDeck[ran].Stats[logic.random])
                    {
                        stats.Add(PlayableCards[i]);
                    }
                }
                // if there are better options to play
                if (stats.Count > 0)
                {
                    List<int> same = new();
                    List<int> higher = new();
                    for (int i = 0; i < stats.Count; i++)
                    {
                        if (deck.CardDeck[stats[i]].Stats[logic.random] == deck.CardDeck[ran].Stats[logic.random])
                        {
                            same.Add(stats[i]);
                        }
                        else
                        {
                            higher.Add(stats[i]);
                        }
                    }
                    // if there are higher numbers to play
                    if (higher.Count > 0)
                    {
                        int chance = Random.Range(0, 10);
                        if (chanceForHigher > chance)
                        {
                            int newCard = Random.Range(0, higher.Count);
                            ResetCriteria(higher[newCard]);
                        }
                        else
                        {
                            ChosenCard(ran);
                            return;
                        }
                    }
                    else
                    {
                        // prioritize lower rarity with equal value
                        List<int> lowerRarity = new();
                        for (int i = 0; i < same.Count; i++)
                        {
                            if ((int)deck.CardDeck[same[i]].CardRarity > (int)deck.CardDeck[ran].CardRarity)
                            {
                                Debug.Log($"Card with {deck.CardDeck[same[i]].CardRarity} rarity found, should be lower than previous card");
                                lowerRarity.Add(same[i]);
                            }
                        }
                        // if there are playable lower rarity cards
                        if (lowerRarity.Count > 0)
                        {
                            Debug.Log(lowerRarity.Count);
                            if (lowerRarity.Count == 1)
                            {
                                Debug.Log("Choosing lower rarity card of same value");
                                ChosenCard(PlayableCards[lowerRarity[0]]);
                                return;
                            }
                            else
                            {
                                List<int> totals = new();
                                int lowest = 99;
                                int lowestIndex = ran;
                                for (int i = 0; i < lowerRarity.Count; i++)
                                {
                                    int total = deck.CardDeck[lowerRarity[i]].Stats[0] + deck.CardDeck[lowerRarity[i]].Stats[1] + deck.CardDeck[lowerRarity[i]].Stats[2] + deck.CardDeck[lowerRarity[i]].Stats[3];
                                    totals.Add(total);
                                }
                                for (int m = 0; m < totals.Count; m++)
                                {
                                    if (totals[m] < lowest)
                                    {
                                        lowest = totals[m];
                                        lowestIndex = m;
                                    }
                                }
                                Debug.Log("Choosing lowest total card value between lower rarities");
                                ChosenCard(PlayableCards[lowestIndex]);
                                return;
                            }
                        }
                        // all cards are equal rarity or higher
                        else
                        {
                            List<int> equalRarity = new();
                            // only takes equal rarity cards (not higher)
                            for (int i = 0; i < same.Count; i++)
                            {
                                if ((int)deck.CardDeck[same[i]].CardRarity == (int)deck.CardDeck[ran].CardRarity)
                                {
                                    Debug.Log($"Card with {deck.CardDeck[same[i]].CardRarity} rarity found, should be equal to previous card");
                                    equalRarity.Add(same[i]);
                                }
                            }
                            if (equalRarity.Count > 0)
                            {
                                if (equalRarity.Count == 1)
                                {
                                    Debug.Log("Playing same card");
                                    ChosenCard(equalRarity[0]);
                                    return;
                                }
                                List<int> totals = new();
                                int lowest = 99;
                                int lowestIndex = ran;
                                for (int i = 0; i < equalRarity.Count; i++)
                                {
                                    int total = deck.CardDeck[equalRarity[i]].Stats[0] + deck.CardDeck[equalRarity[i]].Stats[1] + deck.CardDeck[equalRarity[i]].Stats[2] + deck.CardDeck[equalRarity[i]].Stats[3];
                                    totals.Add(total);
                                }
                                for (int m = 0; m < totals.Count; m++)
                                {
                                    if (totals[m] < lowest)
                                    {
                                        lowest = totals[m];
                                        lowestIndex = m;
                                    }
                                }
                                Debug.Log("Choosing lowest total card value between equal rarities");
                                ChosenCard(PlayableCards[lowestIndex]);
                                return;
                            }
                            else
                            {
                                Debug.Log("All other cards higher rarity choices");
                                ChosenCard(ran);
                                return;
                            }
                        }
                    }
                }
                else
                {
                    ChosenCard(ran);
                    return;
                }
            }
            else
            {
                ChosenCard(ran);
                return;
            }
        }
        else
        {
            ChosenCard(ran);
        }
    }

    void ChosenCard(int ran)
    {
        // sets selected card for ease of access in other scripts
        SelectedCardIndex = ran;
        deck.ExhaustedCard[ran] = true;
        Debug.Log(deck.CardDeck[ran].CardName);
    }
}
