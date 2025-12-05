using UnityEngine;
using UnityEngine.UI;

public class BuildDeck : MonoBehaviour
{
    // will be changed in the future to account for ui rarity sorting


    public GameObject player;
    public PlayerData playerData;

    public GameObject Card;
    public GameObject YourCards;
    public GameObject YourBonusCards;
    public GameObject YourDeck;
    public GameObject SelectedBonusCards;

    private int LegCount = 0;
    private int RareCount = 0;
    private int UncCount = 0;
    private int ComCount = 0;
    private int BonusCount = 0;

    private int maxLeg = 1;
    private int maxRare = 2;
    private int maxUnc = 4;
    private int maxCom = 3;
    private int maxBonus = 5;

    public int[] Rarities = new int[4];
    private int[] maxRarities = new int[4];
    

    private void Start()
    {
        Rarities = new int[] { LegCount, RareCount, UncCount, ComCount };
        maxRarities = new int[] { maxLeg, maxRare, maxUnc, maxCom };
        player = GameObject.Find("player");
        playerData = player.GetComponent<PlayerData>();

        // displays owned cards
        for (int i = 0; i < playerData.ownedCards.Count; i++)
        {
            GameObject card = Instantiate(Card, YourCards.transform);
            card.GetComponent<CardInfo>().Card = playerData.ownedCards[i];
            card.GetComponent<Button>().onClick.AddListener(() => AddCard(card));
        }
        Deck deck = player.GetComponent<Deck>();

        for (int i = 0; i < deck.CardDeck.Length; i++)
        {
            if (deck.CardDeck[i] != null)
            {
                GameObject card = Instantiate(Card, YourDeck.transform);
                card.GetComponent<CardInfo>().Card = deck.CardDeck[i];

                // still have to test this out but this is basically for tracking rarity of cards that are already in the players deck
                Rarities[(int)card.GetComponent<CardInfo>().Card.CardRarity]++;
            }
        }
    }
    
    private void AddCard(GameObject clicked)
    {
        // checks if selected card can be added in relation to card rarity amount limits
        bool valid = false;
        Deck deck = player.GetComponent<Deck>();

        for (int i = 0; i < deck.CardDeck.Length; i++)
        {
            if (deck.CardDeck[i] != null)
            {
                if ((int)deck.CardDeck[i].CardRarity == (int)clicked.GetComponent<CardInfo>().Card.CardRarity)
                {
                    int chosen = (int)clicked.GetComponent<CardInfo>().Card.CardRarity;
                    if (Rarities[chosen] >= maxRarities[chosen])
                    {
                        return;
                    }
                    else
                    {
                        Rarities[chosen]++; valid = true;
                    }
                    break;
                }
            }
            else
            {
                int chosen = (int)clicked.GetComponent<CardInfo>().Card.CardRarity;

                if (Rarities[chosen] < maxRarities[chosen])
                {
                    Rarities[chosen]++; valid = true;
                }
                break;
            }
        }
        // adds card if it can safely be added to deck
        if (valid)
        {
            GameObject card = Instantiate(Card, YourDeck.transform);
            card.GetComponent<CardInfo>().Card = clicked.GetComponent<CardInfo>().Card;
            card.GetComponent<Button>().onClick.AddListener(() => RemoveCard(card));
            clicked.GetComponent<Button>().interactable = false;
            for (int i = 0; i < deck.CardDeck.Length; i++)
            {
                if (deck.CardDeck[i] == null)
                {
                    deck.CardDeck[i] = card.GetComponent<CardInfo>().Card;
                    break;
                }
            }
        }
    }

    private void RemoveCard(GameObject clicked)
    {
        // finds selected card in player deck and nulls value
        for (int i = 0; i < playerData.ownedCards.Count; i++)
        {
            if (YourCards.transform.GetChild(i).GetComponent<CardInfo>().Card == clicked.GetComponent<CardInfo>().Card)
            {
                for (int j = 0; j < player.GetComponent<Deck>().CardDeck.Length; j++)
                {
                    int m = j;
                    if (player.GetComponent<Deck>().CardDeck[m] != null)
                    {
                        if (player.GetComponent<Deck>().CardDeck[m].CardName == clicked.GetComponent<CardInfo>().Card.CardName)
                        {
                            player.GetComponent<Deck>().CardDeck[m] = null;
                            break;
                        }
                    }
                }

                int chosen = (int)clicked.GetComponent<CardInfo>().Card.CardRarity;
                Rarities[chosen]--;
                YourCards.transform.GetChild(i).GetComponent<Button>().interactable = true;
                break;
            }
        }
        Destroy(clicked);
    }

    public void AddBonusCard(int card)
    {
        BonusCount = 0;
        Deck deck = player.GetComponent<Deck>();
        for (int i = 0; i < maxBonus; i++)
        {
            if (deck.bonusCards[i] != null)
            {
                BonusCount++;
            }
            else
            {
                //deck.bonusCards[i] =     WIP
            }
        }
    }
}
